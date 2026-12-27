namespace TuttiBot.Application.Think;

public sealed record AgentAnswer(IReadOnlyList<ActionProposal> Actions, bool More);
