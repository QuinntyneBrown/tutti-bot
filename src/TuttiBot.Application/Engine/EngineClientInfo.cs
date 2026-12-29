namespace TuttiBot.Application.Engine;

public sealed record EngineClientInfo(Guid Id, string Name, bool CanManageSchedules = false, bool CanManageWorkflows = false);
