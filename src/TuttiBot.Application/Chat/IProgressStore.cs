using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Chat;

/// <summary>What a bot is doing and what ended since a time, newest first. Replies to the owner are left out.</summary>
public interface IProgressStore
{
    /// <summary>Waiting and running actions, and those that were done or failed since.</summary>
    IReadOnlyList<BotAction> Actions(Guid botId, DateTimeOffset since, int limit);

    /// <summary>Unfinished jobs that no action started, and those that failed since and were not tried again.</summary>
    IReadOnlyList<EngineRequest> Jobs(Guid botId, DateTimeOffset since, int limit);
}
