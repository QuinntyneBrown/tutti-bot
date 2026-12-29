using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class UncertainSendTests : HostTest
{
    // Traces to: L2-029
    [Fact]
    public async Task Lost_reply_within_24h_retries_with_same_key_and_records_one_job()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.HoldAsync();
        await Tutti.FaultAsync(new { kind = "lose-reply" });

        await host.SendAsync(bot, "First ask");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);
        host.Clock.Advance(TimeSpan.FromSeconds(10));
        await Poll.UntilAsync(async () => (await Tutti.RequestsAsync()).EnumerateArray()
            .Count(r => r.GetProperty("method").GetString() == "POST" && r.GetProperty("path").GetString() == "/api/jobs") == 2);
        await Tutti.ReleaseAsync();
        await host.TranscriptAsync(bot, messages => messages.Count == 2);

        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
        var creates = (await Tutti.RequestsAsync()).EnumerateArray()
            .Where(r => r.GetProperty("method").GetString() == "POST" && r.GetProperty("path").GetString() == "/api/jobs")
            .ToList();
        Assert.Equal(2, creates.Count);
        var keys = creates.Select(c => c.GetProperty("headers").GetProperty("idempotency-key").GetString()).Distinct().ToList();
        Assert.Single(keys);
    }

    // Traces to: L2-029
    [Fact]
    public async Task Unknown_send_past_24h_adopts_existing_job_without_resending()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        await Tutti.FaultAsync(new { kind = "lose-reply" });
        await host.SendAsync(bot, "Search before retry");
        await Poll.UntilAsync(async () => (await Tutti.JobsAsync()).GetArrayLength() == 1);

        var jobId = (await Tutti.JobsAsync())[0].GetProperty("id").GetGuid();
        var db = host.App.Services.GetRequiredService<Database>();
        var requestId = db.Query("SELECT id FROM engine_requests ORDER BY rowid DESC LIMIT 1", r => r.Id(0)).Single();
        var past = host.Clock.GetUtcNow() - TimeSpan.FromHours(25);
        db.Execute(
            "UPDATE engine_requests SET state = 'Unknown', job_id = NULL, first_sent_at = $past, next_try_at = NULL WHERE id = $id",
            ("$past", past), ("$id", requestId));

        await host.App.Services.GetRequiredService<EngineSender>().SendDueAsync(CancellationToken.None);

        var updated = host.App.Services.GetRequiredService<IEngineRequestStore>().Find(requestId)!;
        Assert.Equal(jobId, updated.JobId);
        Assert.Equal(1, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-029
    [Fact]
    public async Task Unreadable_job_list_past_24h_sends_nothing()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var factory = host.App.Services.GetRequiredService<JobFactory>();
        var store = host.App.Services.GetRequiredService<IEngineRequestStore>();
        var request = factory.Draft(new JobSpec(bot, RequestPurpose.Think, "Older ask"));
        var past = host.Clock.GetUtcNow() - TimeSpan.FromHours(25);
        store.Add(request with { State = RequestState.Unknown, FirstSentAt = past, NextTryAt = past });

        await Tutti.StopAsync();
        await host.App.Services.GetRequiredService<EngineSender>().SendDueAsync(CancellationToken.None);
        await Tutti.ResumeAsync();

        var after = store.Find(request.Id)!;
        Assert.Equal(RequestState.Unknown, after.State);
        Assert.Null(after.JobId);
        Assert.Equal(0, (await Tutti.JobsAsync()).GetArrayLength());
    }

    // Traces to: L2-029
    [Fact]
    public async Task Owner_can_resend_or_abandon_an_unknown_request_older_than_seven_days()
    {
        await using var host = await SignedInAsync();
        var bot = await host.CreateBotAsync();
        var factory = host.App.Services.GetRequiredService<JobFactory>();
        var store = host.App.Services.GetRequiredService<IEngineRequestStore>();
        var oldAt = host.Clock.GetUtcNow() - TimeSpan.FromDays(8);

        var toAbandon = factory.Draft(new JobSpec(bot, RequestPurpose.Think, "Abandon me"));
        store.Add(toAbandon with { State = RequestState.Unknown, FirstSentAt = oldAt, NextTryAt = oldAt.AddDays(9) });
        var abandoned = await host.Client.PostAsync($"/api/work/{toAbandon.Id}/abandon", null);
        Assert.Equal(HttpStatusCode.NoContent, abandoned.StatusCode);
        Assert.Equal(RequestState.Cancelled, store.Find(toAbandon.Id)!.State);

        var toResend = factory.Draft(new JobSpec(bot, RequestPurpose.Think, "Resend me"));
        store.Add(toResend with { State = RequestState.Unknown, FirstSentAt = oldAt, NextTryAt = oldAt.AddDays(9) });
        var resent = await host.Client.PostAsync($"/api/work/{toResend.Id}/resend", null);
        Assert.Equal(HttpStatusCode.Accepted, resent.StatusCode);
        var created = await resent.Content.ReadFromJsonAsync<JsonElement>();
        var nextId = created.GetProperty("id").GetGuid();
        Assert.NotEqual(toResend.Id, nextId);
        Assert.Equal(RequestState.Cancelled, store.Find(toResend.Id)!.State);
        Assert.NotNull(store.Find(nextId));
    }
}
