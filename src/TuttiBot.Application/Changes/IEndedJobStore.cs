namespace TuttiBot.Application.Changes;

public interface IEndedJobStore
{
    /// <summary>The bot's handled jobs that an action started, in the order in which they were handled.</summary>
    IReadOnlyList<HandledJob> After(Guid botId, long number, int limit);
}
