namespace TuttiBot.Host;

/// <summary>What the command line and the tests set.</summary>
public sealed record HostSettings
{
    public const int DefaultPort = 7420;

    public required string DataFolder { get; init; }

    /// <summary>0 takes a free port, on 127.0.0.1 only.</summary>
    public int Port { get; init; } = DefaultPort;

    public string UiFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "wwwroot");

    /// <summary>The WhatsApp sidecar is not started when this file is absent.</summary>
    public string SidecarScript { get; init; } = Path.Combine(AppContext.BaseDirectory, "sidecar", "sidecar.js");

    /// <summary>Holds the memory model's two files.</summary>
    public string ModelFolder { get; init; } = Path.Combine(AppContext.BaseDirectory, "model");

    public string NodePath { get; init; } = "node";

    /// <summary>How often unfinished jobs are read.</summary>
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromSeconds(2);
}
