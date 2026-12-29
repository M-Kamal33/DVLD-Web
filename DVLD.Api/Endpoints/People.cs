using System;
using DVLD_Buisness;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using static DVLD.Api.Endpoints.Common;

namespace DVLD.Api.Endpoints;

public record PersonRequest(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
    DateTime DateOfBirth, short Gendor, string Address, string Phone, string Email, int NationalityCountryId);

internal static class People
{
    private static object View(clsPerson p) => new
    {
        p.PersonID, p.NationalNo, p.FirstName, p.SecondName, p.ThirdName, p.LastName,
        p.DateOfBirth, p.Gendor, p.Address, p.Phone, p.Email, p.NationalityCountryID
    };

    private static bool Bad(string value, int max) => string.IsNullOrWhiteSpace(value) || value.Trim().Length > max;

    private static IResult Save(clsPerson p, PersonRequest r)
    {
        if (Bad(r.NationalNo, 20) || Bad(r.FirstName, 20) || Bad(r.SecondName, 20) || Bad(r.LastName, 20) ||
            Bad(r.Address, 500) || Bad(r.Phone, 20) || r.ThirdName?.Length > 20 || r.Email?.Length > 50)
            return Invalid("A required field is empty or too long.");
        if (r.DateOfBirth > DateTime.Today.AddYears(-18) || r.DateOfBirth < DateTime.Today.AddYears(-100))
            return Invalid("Age must be between 18 and 100.");
        if (r.Gendor is < 0 or > 1) return Invalid("Gendor must be 0 (male) or 1 (female).");
        if (clsCountry.Find(r.NationalityCountryId) == null) return Invalid("Unknown country.");

        var other = clsPerson.Find(r.NationalNo.Trim());
        if (other != null && other.PersonID != p.PersonID) return Refuse("This national number is already used.");

        p.NationalNo = r.NationalNo.Trim();
        p.FirstName = r.FirstName.Trim();
        p.SecondName = r.SecondName.Trim();
        p.ThirdName = r.ThirdName?.Trim() ?? "";
        p.LastName = r.LastName.Trim();
        p.DateOfBirth = r.DateOfBirth;
        p.Gendor = r.Gendor;
        p.Address = r.Address.Trim();
        p.Phone = r.Phone.Trim();
        p.Email = r.Email?.Trim() ?? "";
        p.NationalityCountryID = r.NationalityCountryId;
        return p.Save() ? Results.Ok(View(p)) : Failed();
    }

    public static void MapPeople(this IEndpointRouteBuilder api)
    {
        api.MapGet("/people", () => Rows(clsPerson.GetAllPeople()));
        api.MapGet("/people/{id:int}", (int id) =>
            clsPerson.Find(id) is { } p ? Results.Ok(View(p)) : Missing("Person"));
        api.MapPost("/people", (PersonRequest r) => Save(new clsPerson(), r));
        api.MapPut("/people/{id:int}", (int id, PersonRequest r) =>
            clsPerson.Find(id) is { } p ? Save(p, r) : Missing("Person"));
        api.MapDelete("/people/{id:int}", (int id) =>
        {
            if (!clsPerson.isPersonExist(id)) return Missing("Person");
            return clsPerson.DeletePerson(id) ? Results.NoContent() : Refuse("This person has linked records.");
        });
    }
}
