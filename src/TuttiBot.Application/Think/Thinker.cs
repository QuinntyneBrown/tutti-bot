using TuttiBot.Application.Engine;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Think;

/// <summary>Asks the model for the next step as a Tutti job and reads the answer (L2-010).</summary>
public sealed class Thinker(ContextBuilder context, JobFactory jobs, AnswerValidator validator)
{
    public EngineRequest Ask(Bot bot, WakeUp wakeUp, int step, int attempt) =>
        jobs.Think(bot.Id, wakeUp, step, attempt, context.Build(bot, wakeUp));

    public AgentAnswer? Read(string? output) => validator.Parse(output);
}
