namespace TuttiBot.Infrastructure.Channels;

/// <summary>The line written to the sidecar's standard input. No secret is passed any other way.</summary>
public sealed record SidecarStart(int Protocol, string Secret, string StateKey, string HostUrl, string StateDir);
