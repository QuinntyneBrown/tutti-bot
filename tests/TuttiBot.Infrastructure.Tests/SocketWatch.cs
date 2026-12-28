using System.Collections.Concurrent;
using System.Diagnostics.Tracing;

namespace TuttiBot.Infrastructure.Tests;

/// <summary>Hears every connection and name lookup that managed code of this process starts.</summary>
public sealed class SocketWatch : EventListener
{
    private readonly AsyncLocal<bool> mine = new();

    public SocketWatch() => mine.Value = true;

    public ConcurrentQueue<string> Heard { get; } = new();

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name is "System.Net.Sockets" or "System.Net.NameResolution")
        {
            EnableEvents(source, EventLevel.Informational);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs written)
    {
        // Other tests run beside this one, in their own flows.
        if (mine?.Value == true && written.EventName is "ConnectStart" or "ResolutionStart")
        {
            Heard.Enqueue(written.EventName!);
        }
    }
}
