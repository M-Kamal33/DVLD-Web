using System;
using System.Security.Claims;
using DVLD_Buisness;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using static DVLD.Api.Endpoints.Common;

namespace DVLD.Api.Endpoints;

public record ReplaceRequest(string Reason);
public record DetainRequest(float FineFees);

internal static class Licenses
{
    private static object View(clsLicense l) => new
    {
        l.LicenseID, l.ApplicationID, l.DriverID, l.LicenseClass, l.IssueDate, l.ExpirationDate,
        l.Notes, l.PaidFees, l.IsActive, l.IssueReasonText, l.IsDetained
    };

    // Returns why the license cannot be used, or null when it can.
    private static string Blocked(clsLicense l) =>
        !l.IsActive ? "The license is not active." : l.IsDetained ? "The license is detained." : null;

    public static void MapLicenses(this IEndpointRouteBuilder api)
    {
        var group = api.MapGroup("/licenses/{id:int}");

        group.MapGet("/", (int id) => clsLicense.Find(id) is { } l ? Results.Ok(View(l)) : Missing("License"));

        group.MapPost("/renew", (int id, NotesRequest r, ClaimsPrincipal me) =>
        {
            var l = clsLicense.Find(id);
            if (l == null) return Missing("License");
            if (Blocked(l) is { } why) return Refuse(why);
            if (!l.IsLicenseExpired()) return Refuse("The license has not expired yet.");
            if (r.Notes?.Length > 500) return Invalid("Notes are too long.");
            var renewed = l.RenewLicense(r.Notes?.Trim() ?? "", me.UserId());
            return renewed != null ? Results.Ok(View(renewed)) : Failed();
        });

        group.MapPost("/replace", (int id, ReplaceRequest r, ClaimsPrincipal me) =>
        {
            var l = clsLicense.Find(id);
            if (l == null) return Missing("License");
            if (r.Reason is not ("lost" or "damaged")) return Invalid("Reason must be 'lost' or 'damaged'.");
            if (Blocked(l) is { } why) return Refuse(why);
            var copy = l.Replace(r.Reason == "lost"
                ? clsLicense.enIssueReason.LostReplacement
                : clsLicense.enIssueReason.DamagedReplacement, me.UserId());
            return copy != null ? Results.Ok(View(copy)) : Failed();
        });

        group.MapPost("/detain", (int id, DetainRequest r, ClaimsPrincipal me) =>
        {
            var l = clsLicense.Find(id);
            if (l == null) return Missing("License");
            if (!float.IsFinite(r.FineFees) || r.FineFees < 0 || r.FineFees > 200000) return Invalid("Invalid fine.");
            if (l.IsDetained) return Refuse("The license is already detained.");
            var detainId = l.Detain(r.FineFees, me.UserId());
            return detainId != -1 ? Results.Ok(new { detainId }) : Failed();
        });

        group.MapPost("/release", (int id, ClaimsPrincipal me) =>
        {
            var l = clsLicense.Find(id);
            if (l == null) return Missing("License");
            if (!l.IsDetained) return Refuse("The license is not detained.");
            var applicationId = -1;
            return l.ReleaseDetainedLicense(me.UserId(), ref applicationId)
                ? Results.Ok(new { applicationId })
                : Failed();
        });

        group.MapPost("/international", (int id, ClaimsPrincipal me) =>
        {
            var l = clsLicense.Find(id);
            if (l == null) return Missing("License");
            if (l.LicenseClass != 3) return Refuse("Only a class 3 license qualifies.");
            if (Blocked(l) is { } why) return Refuse(why);
            if (l.IsLicenseExpired()) return Refuse("The license has expired.");
            if (clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(l.DriverID) != -1)
                return Refuse("The driver already has an active international license.");

            var international = new clsInternationalLicense
            {
                ApplicantPersonID = l.DriverInfo.PersonID,
                ApplicationDate = DateTime.Now,
                ApplicationStatus = clsApplication.enApplicationStatus.Completed,
                LastStatusDate = DateTime.Now,
                PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).Fees,
                CreatedByUserID = me.UserId(),
                DriverID = l.DriverID,
                IssuedUsingLocalLicenseID = l.LicenseID,
                IssueDate = DateTime.Now,
                ExpirationDate = DateTime.Now.AddYears(1)
            };
            return international.Save()
                ? Results.Ok(new { international.InternationalLicenseID, international.ApplicationID })
                : Failed();
        });
    }
}
