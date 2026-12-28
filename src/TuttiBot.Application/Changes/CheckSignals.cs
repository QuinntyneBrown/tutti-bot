using System.Threading.Channels;

namespace TuttiBot.Application.Changes;

/// <summary>
/// Has one check of a bot run at once instead of at the next heartbeat. A signal is not saved: what it is about is
/// found by the same check after a restart.
/// </summary>
public sealed class CheckSignals
{
    private readonly Channel<(Guid BotId, string Check)> signals = Channel.CreateUnbounded<(Guid, string)>();

    public void Raise(Guid botId, string check) => signals.Writer.TryWrite((botId, check));

    public IAsyncEnumerable<(Guid BotId, string Check)> ReadAllAsync(CancellationToken cancellation) =>
        signals.Reader.ReadAllAsync(cancellation);
}
