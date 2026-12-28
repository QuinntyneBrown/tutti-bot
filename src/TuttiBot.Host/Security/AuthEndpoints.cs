using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Security;

public sealed class AuthEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet(SessionGuard.SignInPath, (
            string? code, SignInLinks links, Sessions sessions, EngineConnection engine, HttpContext context) =>
        {
            var state = code is null ? LinkState.Used : links.Redeem(code);
            if (state != LinkState.Good)
            {
                return Results.Redirect(state == LinkState.Expired ? "/sign-in#late" : "/sign-in#used");
            }

            var (id, token) = sessions.Start();
            // No Secure flag: the address is loopback HTTP.
            context.Response.Cookies.Append(
                Sessions.Cookie, id, new CookieOptions { HttpOnly = true, SameSite = SameSiteMode.Strict, Path = "/" });
            return Results.Redirect($"/sign-in{(engine.Address is null ? "?next=setup" : "")}#token={token}");
        });
        routes.MapGet("/api/session", () => Results.Ok(new { signedIn = true }));
    }
}
