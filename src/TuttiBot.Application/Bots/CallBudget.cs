using TuttiBot.Application.Wake;
using TuttiBot.Domain;

namespace TuttiBot.Application.Bots;

/// <summary>Every model call of a bot is reserved here before it is saved (L2-012).</summary>
public sealed class CallBudget(IWakeStore wakes, IBotStore bots, TimeProvider clock)
{
    public DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public bool TryReserve(Guid botId) =>
        bots.Find(botId) is { } bot && wakes.TryReserveCall(botId, Today, bot.Limits.DailyCalls, clock.GetUtcNow());

    public CallsToday UsedToday(Guid botId) => wakes.Calls(botId, Today);

    /// <exception cref="DomainException">The bot has no call left today.</exception>
    public void Reserve(Guid botId)
    {
        if (!TryReserve(botId))
        {
            throw new DomainException("dailyCalls", "I didn’t start that job: I’ve reached today’s limit.");
        }
    }
}
