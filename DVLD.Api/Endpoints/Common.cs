using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace DVLD.Api.Endpoints;

internal static class Common
{
    public static int UserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier));

    // Turns the DataTables returned by the business layer into JSON arrays.
    public static IResult Rows(DataTable table) => Results.Ok(table.Rows.Cast<DataRow>().Select(row =>
        table.Columns.Cast<DataColumn>()
            .Where(c => c.ColumnName != "Password")
            .ToDictionary(c => c.ColumnName, c => row[c] == System.DBNull.Value ? null : row[c])).ToList());

    public static IResult Missing(string what) => Results.NotFound(new { error = what + " was not found." });
    public static IResult Refuse(string why) => Results.Conflict(new { error = why });
    public static IResult Invalid(string why) => Results.BadRequest(new { error = why });
    public static IResult Failed() => Results.Problem("The data could not be saved.");
}
