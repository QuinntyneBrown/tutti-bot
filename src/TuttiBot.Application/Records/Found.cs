namespace TuttiBot.Application.Records;

/// <summary>At most <see cref="Most"/> rows and how many more match.</summary>
public sealed record Found<T>(IReadOnlyList<T> Rows, int Remaining)
{
    public const int Most = 50;
}
