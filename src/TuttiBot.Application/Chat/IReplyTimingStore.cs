namespace TuttiBot.Application.Chat;

/// <summary>Timings are saved with their reply, by <see cref="Actions.IActionStore.CompleteWithMessage"/>.</summary>
public interface IReplyTimingStore
{
    /// <summary>The newest timings, at most <paramref name="limit"/>.</summary>
    IReadOnlyList<ReplyTiming> Latest(int limit);
}
