namespace TuttiBot.Application.Changes;

/// <summary>The files that a bot was told of or that were there before its folder was watched.</summary>
public interface ISeenFileStore
{
    IReadOnlySet<string> Paths(Guid botId);
}
