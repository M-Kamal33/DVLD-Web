using System.Security.Claims;
using System.Threading.Tasks;
using DVLD_Buisness;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using static DVLD.Api.Endpoints.Common;

namespace DVLD.Api.Endpoints;

public record LoginRequest(string UserName, string Password);
public record NewUserRequest(int PersonId, string UserName, string Password);
public record PasswordRequest(string CurrentPassword, string NewPassword);
public record ActiveRequest(bool IsActive);

internal static class Accounts
{
    private static bool ValidPassword(string p) => !string.IsNullOrWhiteSpace(p) && p.Length <= 20;

    public static void MapAccounts(this IEndpointRouteBuilder api)
    {
        api.MapPost("/auth/login", async (LoginRequest r, HttpContext http) =>
        {
            var user = clsUser.FindByUsernameAndPassword(r.UserName ?? "", r.Password ?? "");
            if (user == null || !user.IsActive) return Results.Unauthorized();

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            }, CookieAuthenticationDefaults.AuthenticationScheme);

            await http.SignInAsync(new ClaimsPrincipal(identity));
            return Results.Ok(new { user.UserID, user.UserName });
        }).AllowAnonymous().RequireRateLimiting("login");

        api.MapGet("/auth/me", (ClaimsPrincipal me) =>
            Results.Ok(new { userID = me.UserId(), userName = me.Identity.Name }));

        api.MapPost("/auth/logout", async (HttpContext http) =>
        {
            await http.SignOutAsync();
            return Results.NoContent();
        });

        api.MapGet("/users", () => Rows(clsUser.GetAllUsers()));

        api.MapPost("/users", (NewUserRequest r) =>
        {
            var name = r.UserName?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > 20 || !ValidPassword(r.Password))
                return Invalid("User name and password are required, up to 20 characters.");
            if (!clsPerson.isPersonExist(r.PersonId)) return Missing("Person");
            if (clsUser.isUserExistForPersonID(r.PersonId)) return Refuse("This person already has a user.");
            if (clsUser.isUserExist(name)) return Refuse("This user name is taken.");

            var user = new clsUser { PersonID = r.PersonId, UserName = name, Password = r.Password, IsActive = true };
            return user.Save() ? Results.Ok(new { user.UserID, user.UserName }) : Failed();
        });

        api.MapPut("/users/{id:int}/active", (int id, ActiveRequest r, ClaimsPrincipal me) =>
        {
            var user = clsUser.FindByUserID(id);
            if (user == null) return Missing("User");
            if (id == me.UserId() && !r.IsActive) return Refuse("You cannot deactivate yourself.");
            user.IsActive = r.IsActive;
            return user.Save() ? Results.NoContent() : Failed();
        });

        api.MapPut("/users/me/password", (PasswordRequest r, ClaimsPrincipal me) =>
        {
            var user = clsUser.FindByUserID(me.UserId());
            if (user.Password != r.CurrentPassword) return Invalid("The current password is wrong.");
            if (!ValidPassword(r.NewPassword)) return Invalid("The new password must be 1 to 20 characters.");
            user.Password = r.NewPassword;
            return user.Save() ? Results.NoContent() : Failed();
        });
    }
}
