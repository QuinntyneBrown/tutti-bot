namespace TuttiBot.Application.Engine;

public interface IJobListStore
{
    /// <summary>Every unfinished job and the last ones that ended, newest first. Withdrawn ones are left out.</summary>
    IReadOnlyList<ListedJob> Latest(int ended);
}
