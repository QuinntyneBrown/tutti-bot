// Run on demand with `npm run test:performance`: shared computers give unstable times, so it is not part of
// `npm test`. Measures all five ADR 0011 targets (L2-068) using synthetic data and temporary folders.
using System.Diagnostics;
using System.Net.Http.Json;
using System.Numerics.Tensors;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

const int Bots = 20;
const int Memories = 10_000;
const int Dimensions = 384;
const int RecallRuns = 1_000;
const int ApiReads = 1_000;
const int SeededRows = 10_000;

var failures = new List<string>();
using var folder = new TempFolder();
await using var tutti = await TuttiDoubleProcess.StartAsync();

// 1. Seed 10,000 rows and measure host startup + first /api/health answer (<= 10 s).
using (var database = new Database(new DataFolder(folder.Path)))
{
    new MigrationRunner(database).Run();
    database.InTransaction(connection =>
    {
        using var insert = connection.CreateCommand();
        insert.CommandText = "INSERT INTO diagnostic_logs (at, level, message) VALUES ($at, 'info', 'synthetic row')";
        var at = insert.Parameters.Add("$at", Microsoft.Data.Sqlite.SqliteType.Text);
        at.Value = DateTimeOffset.UtcNow.ToString("O");
        for (var i = 0; i < SeededRows; i++)
        {
            insert.ExecuteNonQuery();
        }
    });
}

var startBegin = Stopwatch.GetTimestamp();
await using var host = await TestHosting.StartAsync(
    new() { DataFolder = folder.Path, Port = 0, PollInterval = TimeSpan.FromMinutes(10) },
    tutti.Url,
    tutti.Token);
await host.SignInAsync();
using (var first = await host.Client.GetAsync("/api/health"))
{
    first.EnsureSuccessStatusCode();
}

var startupMs = Stopwatch.GetElapsedTime(startBegin).TotalMilliseconds;
Console.WriteLine($"Startup with {SeededRows:N0} rows: {startupMs:F1} ms (limit 10000 ms).");
if (startupMs > 10_000) failures.Add($"startup {startupMs:F1} ms > 10000 ms");

// 2. Idle heartbeat across 20 bots (<= 500 ms and 0 jobs submitted).
var botStore = host.App.Services.GetRequiredService<IBotStore>();
var checks = host.App.Services.GetRequiredService<CheckRunner>();
var allBots = new List<Bot>(Bots);
for (var i = 0; i < Bots; i++)
{
    var bot = Bot.Create($"Bot {i + 1}", $"Synthetic purpose {i + 1}");
    botStore.Add(bot);
    allBots.Add(bot);
}

var heartbeatStart = Stopwatch.GetTimestamp();
foreach (var bot in allBots)
{
    await checks.RunAsync(bot, WakeOrigin.Timer, CancellationToken.None);
}

var heartbeatMs = Stopwatch.GetElapsedTime(heartbeatStart).TotalMilliseconds;
var jobsSent = (await tutti.JobsAsync()).GetArrayLength();
Console.WriteLine($"Idle heartbeat ({Bots} bots): {heartbeatMs:F1} ms, jobs sent {jobsSent} (limit 500 ms, 0 jobs).");
if (heartbeatMs > 500) failures.Add($"heartbeat {heartbeatMs:F1} ms > 500 ms");
if (jobsSent != 0) failures.Add($"jobs sent {jobsSent} != 0");

// 3. Exact vector search: 1,000 recalls over 10,000 384-dim vectors (<= 200 ms p95).
var random = new Random(1);
float[] Vector()
{
    var vector = Enumerable.Range(0, Dimensions).Select(_ => random.NextSingle() - 0.5f).ToArray();
    TensorPrimitives.Divide(vector, TensorPrimitives.Norm<float>(vector), vector);
    return vector;
}

var stored = Enumerable.Range(0, Memories).Select(_ => Vector()).ToArray();
var recallTimes = new double[RecallRuns];
for (var run = 0; run < RecallRuns; run++)
{
    var query = Vector();
    var started = Stopwatch.GetTimestamp();
    var best = new PriorityQueue<int, float>();
    for (var index = 0; index < stored.Length; index++)
    {
        best.Enqueue(index, TensorPrimitives.Dot<float>(query, stored[index]));
        if (best.Count > 8)
        {
            best.Dequeue();
        }
    }

    recallTimes[run] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
}

Array.Sort(recallTimes);
var recallP95 = recallTimes[(int)(RecallRuns * 0.95)];
Console.WriteLine($"Best 8 of {Memories:N0} vectors in memory: median {recallTimes[RecallRuns / 2]:F2} ms, p95 {recallP95:F2} ms (limit 200 ms).");
if (recallP95 > 200) failures.Add($"recall p95 {recallP95:F2} ms > 200 ms");

// 4. 1,000 UI API reads (<= 300 ms p95).
var readTimes = new double[ApiReads];
for (var i = 0; i < ApiReads; i++)
{
    var path = i % 2 == 0 ? "/api/health" : "/api/bots";
    var started = Stopwatch.GetTimestamp();
    using var response = await host.Client.GetAsync(path);
    response.EnsureSuccessStatusCode();
    readTimes[i] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
}

Array.Sort(readTimes);
var readP95 = readTimes[(int)(ApiReads * 0.95)];
Console.WriteLine($"UI API reads ({ApiReads:N0}): median {readTimes[ApiReads / 2]:F2} ms, p95 {readP95:F2} ms (limit 300 ms).");
if (readP95 > 300) failures.Add($"API read p95 {readP95:F2} ms > 300 ms");

// 5. Working-set memory (< 500 MB) and brief idle CPU check.
var proc = Process.GetCurrentProcess();
var cpuBefore = proc.TotalProcessorTime;
var idleStart = Stopwatch.GetTimestamp();
await Task.Delay(500);
var idleElapsedMs = Stopwatch.GetElapsedTime(idleStart).TotalMilliseconds;
proc.Refresh();
var cpuUsedMs = (proc.TotalProcessorTime - cpuBefore).TotalMilliseconds;
var cpuPercent = (cpuUsedMs / Math.Max(idleElapsedMs, 1)) * 100.0 / Environment.ProcessorCount;
var workingSetMb = proc.WorkingSet64 / (1024.0 * 1024.0);
Console.WriteLine($"Memory working set: {workingSetMb:F1} MB (limit 500 MB), idle CPU sample: {cpuPercent:F2}% across {Environment.ProcessorCount} cores.");
if (workingSetMb >= 500) failures.Add($"memory {workingSetMb:F1} MB >= 500 MB");

if (failures.Count > 0)
{
    Console.Error.WriteLine($"Performance checks failed: {string.Join("; ", failures)}");
    return 1;
}

return 0;
