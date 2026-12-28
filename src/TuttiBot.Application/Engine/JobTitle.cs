using TuttiBot.Application.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Engine;

/// <summary>What a job is for, where the owner reads it.</summary>
public static class JobTitle
{
    /// <summary>A job that an action started goes by the action's name.</summary>
    public static string Of(RequestPurpose purpose, string? actionKind, string? actionValues) =>
        actionKind is null || actionValues is null ? Of(purpose) : ActionTitle.Of(actionKind, actionValues);

    public static string Of(RequestPurpose purpose) => purpose switch
    {
        RequestPurpose.Think => "Think about what to do next",
        RequestPurpose.Extract => "Find what to remember in the chat",
        RequestPurpose.Compare => "Compare new memories with earlier ones",
        RequestPurpose.Minutes => "Write the minutes of a meeting",
        RequestPurpose.Research => "Research",
        RequestPurpose.Photo => "Edit photos",
        _ => "Run a general job",
    };
}
