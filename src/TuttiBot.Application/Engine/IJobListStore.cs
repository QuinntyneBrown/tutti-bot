namespace TuttiBot.Application.Engine;

public interface IJobListStore
{
    /// <summary>Every unfinished job and the last ones that ended, newest first. Withdrawn ones are left out.</summary>
    IReadOnlyList<ListedJob> Latest(int ended);

    /// <summary>Null when there is no such job or it was withdrawn.</summary>
    ListedJob? Find(Guid id);
}
