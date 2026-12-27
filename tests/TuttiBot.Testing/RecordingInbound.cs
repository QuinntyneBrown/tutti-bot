using System.Collections.Concurrent;
using TuttiBot.Application.Channels;

namespace TuttiBot.Testing;

public sealed class RecordingInbound : IInboundWhatsApp
{
    public ConcurrentQueue<SidecarEvent> Messages { get; } = new();

    public bool TryAccept(SidecarEvent message)
    {
        Messages.Enqueue(message);
        return true;
    }
}
