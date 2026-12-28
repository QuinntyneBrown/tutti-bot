using TuttiBot.Application.Engine;
using TuttiBot.Application.Wake;
using TuttiBot.Domain;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

/// <summary>Asks the model for the next step as a Tutti job and reads the answer (L2-010).</summary>
public sealed class Thinker(ContextBuilder context, JobFactory jobs, AnswerValidator validator, IWakeStore wakes)
{
    public EngineRequest Ask(Bot bot, WakeUp wakeUp, int step, int attempt, int rebuild, Guid? retryOf)
    {
        var prompt = context.Build(bot, wakeUp);
        if (prompt.Tainted)
        {
            wakes.MarkTainted(wakeUp.Id);
        }

        var request = jobs.Think(bot.Id, wakeUp, step, attempt, rebuild, prompt, retryOf);
        return request.State == RequestState.Refused
            ? throw new DomainException("prompt", "Too much to take in. Try a shorter message.")
            : request;
    }

    public AgentAnswer? Read(string? output) => validator.Parse(output);
}
