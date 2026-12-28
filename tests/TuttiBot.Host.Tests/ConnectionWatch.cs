using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Net;
using System.Net.Sockets;

namespace TuttiBot.Host.Tests;

/// <summary>
/// Notes where this process connects and which names it looks up. It hears the whole process, other tests included:
/// none of them may leave the computer either.
/// </summary>
internal sealed class ConnectionWatch : EventListener
{
    public ConcurrentBag<IPEndPoint> Connected { get; } = [];

    public ConcurrentBag<string> LookedUp { get; } = [];

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name is "System.Net.Sockets" or "System.Net.NameResolution")
        {
            EnableEvents(source, EventLevel.Informational);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs written)
    {
        if (written.EventName == "ConnectStart")
        {
            Connected.Add(Parse((string)written.Payload![0]!));
        }
        else if (written.EventName == "ResolutionStart")
        {
            LookedUp.Add((string)written.Payload![0]!);
        }
    }

    /// <summary>Reads what a socket address prints: the family, its length and its bytes after the family.</summary>
    internal static IPEndPoint Parse(string address)
    {
        var parts = address.Split(':', 3);
        var bytes = parts[2].Trim('{', '}').Split(',').Select(byte.Parse).ToArray();
        var family = Enum.Parse<AddressFamily>(parts[0]);
        var socket = new SocketAddress(family, bytes.Length + 2);
        for (var at = 0; at < bytes.Length; at++)
        {
            socket[at + 2] = bytes[at];
        }

        return (IPEndPoint)new IPEndPoint(family == AddressFamily.InterNetwork ? IPAddress.Any : IPAddress.IPv6Any, 0).Create(socket);
    }
}
