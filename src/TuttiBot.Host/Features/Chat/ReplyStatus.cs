using TuttiBot.Application.Engine;
using TuttiBot.Application.Wake;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Host.Features.Chat;

public sealed class ReplyStatus(IWakeStore wakes, IEngineRequestStore requests, EngineStatus engine)
{
    public ReplyState For(Bot bot)
    {
        var held = wakes.Held(HeldReason.DailyLimit).Any(wake => wake.BotId == bot.Id);
        var open = wakes.Open().LastOrDefault(wake => wake.BotId == bot.Id && wake.Origin == WakeOrigin.Message);
        if (open is null)
        {
            return bot.Status == BotStatus.Paused ? new(false, $"{bot.Name} is paused.")
                : new(false, held ? $"{bot.Name} has reached today’s limit." : null);
        }

        var detail = engine.State switch
        {
            EngineState.Unreachable => "Tutti isn’t answering. The message is kept and will be tried again.",
            EngineState.TokenRejected => "Tutti refused the token.",
            EngineState.NotConfigured => "Tutti isn’t set up yet. The message is kept.",
            _ => requests.FindStep(open.Id, open.StepCount + 1)?.WaitingMessage,
        };
        return new(true, detail);
    }
}
