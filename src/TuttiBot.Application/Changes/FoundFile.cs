namespace TuttiBot.Application.Changes;

/// <summary>One look at a file or link in a watched folder.</summary>
/// <param name="LeadsOutside">It is a link that ends outside the folder, so it is never read.</param>
public sealed record FoundFile(string Path, long Size, DateTimeOffset ModifiedAt, bool LeadsOutside = false);
