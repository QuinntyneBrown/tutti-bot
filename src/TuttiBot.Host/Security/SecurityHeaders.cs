namespace TuttiBot.Host.Security;

public sealed class SecurityHeaders(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        headers.ContentSecurityPolicy = Policy(nonce: null);
        headers.XContentTypeOptions = "nosniff";
        headers["Referrer-Policy"] = "no-referrer";
        headers.CacheControl = "no-store";
        return next(context);
    }

    /// <summary>The nonce lets Angular add its component styles to the one page that carries it.</summary>
    public static string Policy(string? nonce) =>
        "default-src 'self'; script-src 'self'; style-src 'self'" + (nonce is null ? "" : $" 'nonce-{nonce}'")
        + "; img-src 'self' data:; connect-src 'self'; object-src 'none'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'";
}
