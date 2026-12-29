using TuttiBot.Application.Changes;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Infrastructure.Engine;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class NativeEngineCapabilitiesTests : IAsyncLifetime
{
    private readonly TempFolder folder = new();
    private readonly InMemorySecretStore secrets = new();
    private TuttiDoubleProcess tutti = null!;
    private Database database = null!;
    private TuttiEngineClient client = null!;

    public async Task InitializeAsync()
    {
        tutti = await TuttiDoubleProcess.StartAsync();
        database = new Database(new DataFolder(folder.Path));
        new MigrationRunner(database).Run();
        var settings = new SqliteSettingStore(database);
        settings.Set(SettingKeys.EngineAddress, tutti.Url.ToString());
        secrets.Set(SecretNames.TuttiToken, tutti.Token);
        client = new TuttiEngineClient(new HttpClient(), settings, secrets);
    }

    public async Task DisposeAsync()
    {
        await tutti.DisposeAsync();
        database.Dispose();
        folder.Dispose();
    }

    // Traces to: L2-032
    [Fact]
    public async Task Without_permissions_client_reports_false_and_write_calls_are_refused()
    {
        var info = await client.GetClientAsync(default);
        Assert.False(info.CanManageSchedules);
        Assert.False(info.CanManageWorkflows);

        var scheduleError = await Assert.ThrowsAsync<EngineRefusedException>(() =>
            client.CreateScheduleAsync(new("Morning brief", "0 8 * * *", "Summarize"), default));
        Assert.Equal(403, scheduleError.Status);

        var workflowError = await Assert.ThrowsAsync<EngineRefusedException>(() =>
            client.CreateWorkflowAsync(new("Research flow", ["Gather", "Report"]), default));
        Assert.Equal(403, workflowError.Status);

        Assert.Empty(await client.ListWorkflowsAsync(default));
    }

    // Traces to: L2-032
    [Fact]
    public async Task With_permissions_client_manages_only_its_own_schedules_and_workflows()
    {
        var externalScheduleId = Guid.NewGuid();
        var externalWorkflowId = Guid.NewGuid();
        await tutti.PermissionsAsync(schedules: true, workflows: true);
        await tutti.SeedExternalAsync(
            schedules: [new { id = externalScheduleId, name = "Other schedule", cron = "0 9 * * *", prompt = "Other" }],
            workflows: [new { id = externalWorkflowId, name = "Other workflow", steps = new[] { "Other" } }]);

        var info = await client.GetClientAsync(default);
        Assert.True(info.CanManageSchedules);
        Assert.True(info.CanManageWorkflows);

        var schedule = await client.CreateScheduleAsync(new("Daily check", "0 8 * * *", "Check updates"), default);
        var schedules = await client.ListSchedulesAsync(default);
        Assert.Equal([schedule.Id], schedules.Select(s => s.Id));

        var workflow = await client.CreateWorkflowAsync(new("Summary flow", ["Collect", "Draft"]), default);
        var workflows = await client.ListWorkflowsAsync(default);
        Assert.Equal([workflow.Id], workflows.Select(w => w.Id));

        var deniedSchedule = await Assert.ThrowsAsync<EngineRefusedException>(() =>
            client.DeleteScheduleAsync(externalScheduleId, default));
        Assert.Equal(403, deniedSchedule.Status);

        var deniedWorkflow = await Assert.ThrowsAsync<EngineRefusedException>(() =>
            client.DeleteWorkflowAsync(externalWorkflowId, default));
        Assert.Equal(403, deniedWorkflow.Status);

        await client.DeleteScheduleAsync(schedule.Id, default);
        Assert.Empty(await client.ListSchedulesAsync(default));

        await client.DeleteWorkflowAsync(workflow.Id, default);
        Assert.Empty(await client.ListWorkflowsAsync(default));
    }
}
