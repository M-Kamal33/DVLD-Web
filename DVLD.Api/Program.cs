using System;
using System.Security.Claims;
using System.Threading.RateLimiting;
using DVLD.Api.Endpoints;
using DVLD_Buisness;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

DVLD_DataAccess.clsDataAccessSettings.ConnectionString =
    builder.Configuration.GetConnectionString("DVLD")
    ?? throw new InvalidOperationException("Connection string 'DVLD' is missing.");

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Strict;
        o.ExpireTimeSpan = TimeSpan.FromHours(8);
        o.Events.OnRedirectToLogin = c => { c.Response.StatusCode = 401; return System.Threading.Tasks.Task.CompletedTask; };
        o.Events.OnRedirectToAccessDenied = c => { c.Response.StatusCode = 403; return System.Threading.Tasks.Task.CompletedTask; };
        o.Events.OnValidatePrincipal = async c =>
        {
            // A deactivated or deleted user loses access on the next request.
            var user = clsUser.FindByUserID(c.Principal.UserId());
            if (user == null || !user.IsActive)
            {
                c.RejectPrincipal();
                await c.HttpContext.SignOutAsync();
            }
        };
    });

// Every endpoint needs a signed-in user unless it says otherwise.
builder.Services.AddAuthorization(o =>
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// The web interface in wwwroot. The files are public; the data behind them is not.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");
api.MapAccounts();
api.MapPeople();
api.MapLookups();
api.MapApplications();
api.MapLicenses();

app.Run();
