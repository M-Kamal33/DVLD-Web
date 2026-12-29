using System;
using System.Security.Claims;
using DVLD_Buisness;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using static DVLD.Api.Endpoints.Common;

namespace DVLD.Api.Endpoints;

public record LocalApplicationRequest(int PersonId, int LicenseClassId);
public record AppointmentRequest(DateTime Date);
public record TestResultRequest(bool Passed, string Notes);
public record NotesRequest(string Notes);

internal static class Applications
{
    private static clsLocalDrivingLicenseApplication Find(int id) =>
        clsLocalDrivingLicenseApplication.FindByLocalDrivingAppLicenseID(id);

    private static bool IsOpen(clsApplication a) => a.ApplicationStatus == clsApplication.enApplicationStatus.New;

    private static clsApplication Completed(int personId, clsApplication.enApplicationType type, int userId) => new()
    {
        ApplicantPersonID = personId,
        ApplicationDate = DateTime.Now,
        ApplicationTypeID = (int)type,
        ApplicationStatus = clsApplication.enApplicationStatus.Completed,
        LastStatusDate = DateTime.Now,
        PaidFees = clsApplicationType.Find((int)type).Fees,
        CreatedByUserID = userId
    };

    public static void MapApplications(this IEndpointRouteBuilder api)
    {
        var group = api.MapGroup("/local-applications");

        group.MapGet("/", () => Rows(clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications()));

        group.MapGet("/{id:int}", (int id) => Find(id) is { } a
            ? Results.Ok(new
            {
                a.LocalDrivingLicenseApplicationID, a.ApplicationID, a.ApplicantPersonID, a.LicenseClassID,
                a.ApplicationDate, a.StatusText, a.PaidFees, PassedTests = a.GetPassedTestCount()
            })
            : Missing("Application"));

        group.MapPost("/", (LocalApplicationRequest r, ClaimsPrincipal me) =>
        {
            var person = clsPerson.Find(r.PersonId);
            if (person == null) return Missing("Person");
            var licenseClass = clsLicenseClass.Find(r.LicenseClassId);
            if (licenseClass == null) return Missing("License class");
            if (person.DateOfBirth > DateTime.Today.AddYears(-licenseClass.MinimumAllowedAge))
                return Refuse("The person is under the minimum age for this class.");
            if (clsApplication.GetActiveApplicationIDForLicenseClass(r.PersonId,
                    clsApplication.enApplicationType.NewDrivingLicense, r.LicenseClassId) != -1)
                return Refuse("The person already has an open application for this class.");
            if (clsLicense.IsLicenseExistByPersonID(r.PersonId, r.LicenseClassId))
                return Refuse("The person already has a license of this class.");

            var a = new clsLocalDrivingLicenseApplication
            {
                ApplicantPersonID = r.PersonId,
                ApplicationDate = DateTime.Now,
                ApplicationTypeID = (int)clsApplication.enApplicationType.NewDrivingLicense,
                ApplicationStatus = clsApplication.enApplicationStatus.New,
                LastStatusDate = DateTime.Now,
                PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewDrivingLicense).Fees,
                CreatedByUserID = me.UserId(),
                LicenseClassID = r.LicenseClassId
            };
            return a.Save()
                ? Results.Ok(new { a.LocalDrivingLicenseApplicationID, a.ApplicationID })
                : Failed();
        });

        group.MapPost("/{id:int}/cancel", (int id) =>
        {
            var a = Find(id);
            if (a == null) return Missing("Application");
            if (!IsOpen(a)) return Refuse("Only a new application can be cancelled.");
            return a.Cancel() ? Results.NoContent() : Failed();
        });

        // Test types: 1 = vision, 2 = written, 3 = street.
        group.MapGet("/{id:int}/tests/{type:int:range(1,3)}/appointments", (int id, int type) =>
            Rows(clsTestAppointment.GetApplicationTestAppointmentsPerTestType(id, (clsTestType.enTestType)type)));

        group.MapPost("/{id:int}/tests/{type:int:range(1,3)}/appointments",
            (int id, int type, AppointmentRequest r, ClaimsPrincipal me) =>
        {
            var testType = (clsTestType.enTestType)type;
            var a = Find(id);
            if (a == null) return Missing("Application");
            if (!IsOpen(a)) return Refuse("The application is not open.");
            if (r.Date.Date < DateTime.Today) return Invalid("The date cannot be in the past.");
            if (a.IsThereAnActiveScheduledTest(testType)) return Refuse("There is already an open appointment.");
            if (a.DoesPassTestType(testType)) return Refuse("This test is already passed.");
            if (!a.DoesPassPreviousTest(testType)) return Refuse("The previous test must be passed first.");

            var appointment = new clsTestAppointment
            {
                TestTypeID = testType,
                LocalDrivingLicenseApplicationID = id,
                AppointmentDate = r.Date,
                PaidFees = clsTestType.Find(testType).Fees,
                CreatedByUserID = me.UserId()
            };
            if (a.DoesAttendTestType(testType))
            {
                var retake = Completed(a.ApplicantPersonID, clsApplication.enApplicationType.RetakeTest, me.UserId());
                if (!retake.Save()) return Failed();
                appointment.RetakeTestApplicationID = retake.ApplicationID;
            }
            return appointment.Save()
                ? Results.Ok(new { appointment.TestAppointmentID, appointment.RetakeTestApplicationID })
                : Failed();
        });

        api.MapPost("/appointments/{id:int}/result", (int id, TestResultRequest r, ClaimsPrincipal me) =>
        {
            var appointment = clsTestAppointment.Find(id);
            if (appointment == null) return Missing("Appointment");
            if (appointment.IsLocked || appointment.TestID != -1) return Refuse("A result is already recorded.");
            if (r.Notes?.Length > 500) return Invalid("Notes are too long.");
            var a = Find(appointment.LocalDrivingLicenseApplicationID);
            if (a == null || !IsOpen(a)) return Refuse("The application is not open.");

            var test = new clsTest
            {
                TestAppointmentID = id,
                TestResult = r.Passed,
                Notes = r.Notes?.Trim() ?? "",
                CreatedByUserID = me.UserId()
            };
            return test.Save() ? Results.Ok(new { test.TestID }) : Failed();
        });

        group.MapPost("/{id:int}/license", (int id, NotesRequest r, ClaimsPrincipal me) =>
        {
            var a = Find(id);
            if (a == null) return Missing("Application");
            if (!IsOpen(a)) return Refuse("The application is not open.");
            if (!a.PassedAllTests()) return Refuse("All three tests must be passed first.");
            if (a.IsLicenseIssued()) return Refuse("The person already has a license of this class.");
            if (r.Notes?.Length > 500) return Invalid("Notes are too long.");

            var licenseId = a.IssueLicenseForTheFirtTime(r.Notes?.Trim() ?? "", me.UserId());
            return licenseId != -1 ? Results.Ok(new { licenseId }) : Failed();
        });
    }
}
