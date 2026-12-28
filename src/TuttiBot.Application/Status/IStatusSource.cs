namespace TuttiBot.Application.Status;

/// <summary>Reads one kind of condition from saved state. Each has a class of its own, found by its registration.</summary>
public interface IStatusSource
{
    IEnumerable<SystemCondition> Read();
}
