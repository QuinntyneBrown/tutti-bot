namespace TuttiBot.Application.Engine;

public sealed record NativeWorkflowSpec(string Name, IReadOnlyList<string> Steps);
