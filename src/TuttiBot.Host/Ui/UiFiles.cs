using Microsoft.AspNetCore.StaticFiles;
using TuttiBot.Host.Security;

namespace TuttiBot.Host.Ui;

/// <summary>Serves the built web application, and its one page for every screen address.</summary>
public sealed class UiFiles(RequestDelegate next, HostSettings options)
{
    public const string NoncePlaceholder = "__CSP_NONCE__";
    private static readonly FileExtensionContentTypeProvider Types = new();

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";
        if ((!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
            || context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        var root = Path.GetFullPath(options.UiFolder) + Path.DirectorySeparatorChar;
        var file = Path.GetFullPath(Path.Combine(root, path.TrimStart('/')));
        if (file.StartsWith(root, StringComparison.Ordinal) && Path.GetFileName(file) != "index.html" && File.Exists(file))
        {
            context.Response.ContentType = Types.TryGetContentType(file, out var type) ? type : "application/octet-stream";
            await context.Response.SendFileAsync(file, context.RequestAborted);
            return;
        }

        var page = Path.Combine(root, "index.html");
        if ((Path.HasExtension(path) && !path.EndsWith("/index.html", StringComparison.Ordinal)) || !File.Exists(page))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        var nonce = Hashes.NewSecret();
        context.Response.Headers.ContentSecurityPolicy = SecurityHeaders.Policy(nonce);
        context.Response.ContentType = "text/html; charset=utf-8";
        var html = await File.ReadAllTextAsync(page, context.RequestAborted);
        await context.Response.WriteAsync(html.Replace(NoncePlaceholder, nonce), context.RequestAborted);
    }
}
