using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class NativeSchedulesParityTests : HostTest
{
    // Traces to: L2-032
    [Fact]
    public async Task Coordinator_uses_native_routes_when_permitted_falls_back_otherwise_and_isolates_external_items()
    {
        await using var host = await TestHosting.StartAsync(
            new() { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) },
            Tutti.Url,
            Tutti.Token);
        var coordinator = host.App.Services.GetRequiredService<NativeScheduleCoordinator>();
        var engine = host.App.Services.GetRequiredService<IEngineClient>();

        // 1. Without permission: falls back locally without sending native writes.
        var fallbackSchedule = await coordinator.RegisterScheduleAsync(
            new("Local brief", "0 8 * * *", "Summarize locally"), default);
        var fallbackWorkflow = await coordinator.RegisterWorkflowAsync(
            new("Local flow", ["Check", "Write"]), default);
        Assert.False(fallbackSchedule.Native);
        Assert.False(fallbackWorkflow.Native);
        Assert.Contains(fallbackSchedule.Id, coordinator.LocalScheduleIds);
        Assert.Contains(fallbackWorkflow.Id, coordinator.LocalWorkflowIds);
        Assert.True(await coordinator.RemoveScheduleAsync(fallbackSchedule.Id, default));
        Assert.True(await coordinator.RemoveWorkflowAsync(fallbackWorkflow.Id, default));
        Assert.Empty(coordinator.LocalScheduleIds);
        Assert.Empty(coordinator.LocalWorkflowIds);

        // 2. With permission: delegates natively and isolates external items.
        var externalScheduleId = Guid.NewGuid();
        var externalWorkflowId = Guid.NewGuid();
        await Tutti.PermissionsAsync(schedules: true, workflows: true);
        await Tutti.SeedExternalAsync(
            schedules: [new { id = externalScheduleId, name = "Foreign schedule", cron = "0 7 * * *", prompt = "Foreign" }],
            workflows: [new { id = externalWorkflowId, name = "Foreign workflow", steps = new[] { "Foreign" } }]);

        var nativeSchedule = await coordinator.RegisterScheduleAsync(
            new("Native brief", "0 8 * * *", "Summarize natively"), default);
        var nativeWorkflow = await coordinator.RegisterWorkflowAsync(
            new("Native flow", ["Gather", "Summarize"]), default);
        Assert.True(nativeSchedule.Native);
        Assert.True(nativeWorkflow.Native);
        Assert.Equal([nativeSchedule.Id], (await engine.ListSchedulesAsync(default)).Select(s => s.Id));
        Assert.Equal([nativeWorkflow.Id], (await engine.ListWorkflowsAsync(default)).Select(w => w.Id));

        // 3. Refuses to remove external IDs it did not create.
        Assert.False(await coordinator.RemoveScheduleAsync(externalScheduleId, default));
        Assert.False(await coordinator.RemoveWorkflowAsync(externalWorkflowId, default));

        // 4. Removes its own native items cleanly.
        Assert.True(await coordinator.RemoveScheduleAsync(nativeSchedule.Id, default));
        Assert.True(await coordinator.RemoveWorkflowAsync(nativeWorkflow.Id, default));
        Assert.Empty(await engine.ListSchedulesAsync(default));
        Assert.Empty(await engine.ListWorkflowsAsync(default));
    }
}
