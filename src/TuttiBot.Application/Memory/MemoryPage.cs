using TuttiBot.Domain.Memories;

namespace TuttiBot.Application.Memory;

/// <param name="Page">From 1.</param>
public sealed record MemoryPage(IReadOnlyList<KeptMemory> Items, int Page, int Total)
{
    public const int Size = 50;
}
