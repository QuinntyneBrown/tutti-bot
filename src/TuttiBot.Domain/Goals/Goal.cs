namespace TuttiBot.Domain.Goals;

/// <summary>Something a bot works towards, kept exactly as written.</summary>
/// <param name="Untrusted">Written while outside text was in the prompt, and not yet confirmed by the owner.</param>
public sealed record Goal(
    Guid Id, Guid BotId, string Title, string Description, GoalStatus Status, DateOnly? FollowUpOn, bool Untrusted = false)
{
    public const int TitleLength = 100;
    public const int DescriptionLength = 500;
    public const int MostActive = 10;

    public static Goal Create(Guid botId, string? title, string? description, GoalStatus status, DateOnly? followUpOn) =>
        new Goal(Guid.NewGuid(), botId, "", "", status, followUpOn).Edit(title, description, status, followUpOn);

    /// <exception cref="DomainException">Names every field to fix.</exception>
    public Goal Edit(string? title, string? description, GoalStatus status, DateOnly? followUpOn)
    {
        var errors = new Dictionary<string, string>();
        var name = (title ?? "").Trim();
        if (name.Length is 0 or > TitleLength)
        {
            errors["title"] = name.Length is 0 ? "Enter a title." : "Shorten the title to 100 characters or fewer.";
        }

        if (description?.Length > DescriptionLength)
        {
            errors["description"] = "Shorten the description to 500 characters or fewer.";
        }

        return errors.Count > 0
            ? throw new DomainException(errors)
            : this with { Title = name, Description = description ?? "", Status = status, FollowUpOn = followUpOn };
    }
}
