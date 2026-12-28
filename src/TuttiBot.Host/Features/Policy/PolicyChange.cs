namespace TuttiBot.Host.Features.Policy;

/// <param name="Decisions">Run or Ask by kind; for one bot also null, to follow the default.</param>
public sealed record PolicyChange(Dictionary<string, string?>? Decisions);
