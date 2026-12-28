using TuttiBot.Application.Bots;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Features.Limits;

public sealed class LimitsEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/limits", (Guid botId, IBotStore bots, CallBudget budget, IWakeStore wakes) =>
            bots.Find(botId) is { } bot ? Results.Ok(View(bot, budget, wakes)) : Results.NotFound());
        routes.MapPut("/api/bots/{botId:guid}/limits", (Guid botId, LimitsEdit edit, BotService service, CallBudget budget, IWakeStore wakes) =>
        {
            var limits = BotLimits.Create(
                edit.StepsPerWakeUp, edit.DailyCalls, edit.HeartbeatMinutes, edit.RunningStallMinutes, edit.QueuedStallMinutes);
            return service.Limit(botId, limits) is { } bot ? Results.Ok(View(bot, budget, wakes)) : Results.NotFound();
        });
    }

    private static LimitsView View(Bot bot, CallBudget budget, IWakeStore wakes)
    {
        var (limits, today) = (bot.Limits, budget.UsedToday(bot.Id));
        return new(
            limits.StepsPerWakeUp, limits.DailyCalls, limits.HeartbeatMinutes, limits.RunningStallMinutes, limits.QueuedStallMinutes,
            today.Used, today.Used >= limits.DailyCalls ? today.LastAt : null,
            wakes.Held(HeldReason.DailyLimit).Count(wakeUp => wakeUp.BotId == bot.Id));
    }
}
