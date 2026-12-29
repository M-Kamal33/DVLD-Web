using DVLD_Buisness;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using static DVLD.Api.Endpoints.Common;

namespace DVLD.Api.Endpoints;

internal static class Lookups
{
    public static void MapLookups(this IEndpointRouteBuilder api)
    {
        api.MapGet("/countries", () => Rows(clsCountry.GetAllCountries()));
        api.MapGet("/license-classes", () => Rows(clsLicenseClass.GetAllLicenseClasses()));
        api.MapGet("/application-types", () => Rows(clsApplicationType.GetAllApplicationTypes()));
        api.MapGet("/test-types", () => Rows(clsTestType.GetAllTestTypes()));
        api.MapGet("/drivers", () => Rows(clsDriver.GetAllDrivers()));
        api.MapGet("/drivers/{id:int}/licenses", (int id) => Rows(clsDriver.GetLicenses(id)));
        api.MapGet("/drivers/{id:int}/international-licenses", (int id) => Rows(clsDriver.GetInternationalLicenses(id)));
        api.MapGet("/international-licenses", () => Rows(clsInternationalLicense.GetAllInternationalLicenses()));
        api.MapGet("/detained-licenses", () => Rows(clsDetainedLicense.GetAllDetainedLicenses()));
    }
}
