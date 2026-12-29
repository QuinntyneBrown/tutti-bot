namespace TuttiBot.Application.Engine;

public sealed record NativeWorkflowInfo(Guid Id, string Name, IReadOnlyList<string> Steps);
