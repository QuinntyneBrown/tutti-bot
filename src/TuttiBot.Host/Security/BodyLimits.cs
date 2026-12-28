using Microsoft.AspNetCore.Http.Metadata;

namespace TuttiBot.Host.Security;

/// <summary>The largest body of a route, in bytes. Routing sets it before anything is read.</summary>
public sealed record BodyLimits(long? MaxRequestBodySize) : IRequestSizeLimitMetadata
{
    /// <summary>For every route that names no other.</summary>
    public const long Default = 64 * 1024;

    /// <summary>For what the owner or a contact writes, from the UI or the sidecar.</summary>
    public static readonly BodyLimits Message = new(256 * 1024);

    /// <summary>An output holds up to 256 KiB, and its text can grow in JSON.</summary>
    public static readonly BodyLimits Callback = new(320 * 1024);
}
