using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class StartFailureTests : IDisposable
{
    private readonly TempFolder data = new();

    public void Dispose() => data.Dispose();

    private string ErrorFile => Path.Combine(data.Path, "startup-error.json");

    private static TcpListener Listen(string address)
    {
        var other = new TcpListener(IPAddress.Parse(address), 0);
        other.Start();
        return other;
    }

    private static int PortOf(TcpListener listener) => ((IPEndPoint)listener.LocalEndpoint).Port;

    private HostSettings On(int port) => new() { DataFolder = data.Path, Port = port };

    /// <summary>The built host as its own process, given at most 30 s to exit.</summary>
    private async Task<(int Code, string Output, string Error)> RunAsync(params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var argument in (string[])[Path.Combine(AppContext.BaseDirectory, "TuttiBot.Host.dll"), .. arguments, "--data", data.Path])
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start)!;
        using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        try
        {
            var output = process.StandardOutput.ReadToEndAsync(patience.Token);
            var error = process.StandardError.ReadToEndAsync(patience.Token);
            await process.WaitForExitAsync(patience.Token);
            return (process.ExitCode, await output, await error);
        }
        finally
        {
            process.Kill();
        }
    }

    // Traces to: L2-057
    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    [InlineData("0.0.0.0")]
    [InlineData("::")]
    public async Task A_taken_port_writes_startup_error_json_and_exits_3(string holder)
    {
        using var other = Listen(holder);
        var port = PortOf(other);

        var run = await RunAsync("run", "--port", $"{port}");

        Assert.Equal(StartupException.PortTaken, run.Code);
        Assert.DoesNotContain("is listening", run.Output);
        Assert.Contains($"Port {port} is in use by another program.", run.Error);
        var written = JsonDocument.Parse(await File.ReadAllTextAsync(ErrorFile)).RootElement;
        Assert.Equal("port-taken", written.GetProperty("code").GetString());
        Assert.Equal($"Port {port} is in use by another program.", written.GetProperty("detail").GetString());
    }

    // Traces to: L2-057
    [Fact]
    public async Task The_open_command_tells_the_owner_why_the_host_did_not_start()
    {
        using var other = Listen("127.0.0.1");
        await Assert.ThrowsAsync<StartupException>(() => RunningHost.StartAsync(data.Path, settings: On(PortOf(other))));

        var run = await RunAsync("open", "--print");

        Assert.Equal(1, run.Code);
        Assert.Equal($"Tutti Bot could not start: Port {PortOf(other)} is in use by another program.", run.Error.Trim());
    }

    // Traces to: L2-057
    [Theory]
    [InlineData("")]
    [InlineData("{\"code\":\"port-ta")]
    public async Task The_open_command_says_so_when_the_reason_cannot_be_read(string content)
    {
        await File.WriteAllTextAsync(ErrorFile, content);

        var run = await RunAsync("open", "--print");

        Assert.Equal(1, run.Code);
        Assert.Equal("Tutti Bot could not start: The reason could not be read.", run.Error.Trim());
    }

    // Traces to: L2-057
    [Fact]
    public async Task A_second_start_exits_2_without_writing_the_database()
    {
        using var held = InstanceLock.TryAcquire(data.Path);

        var run = await RunAsync("run", "--port", "0");

        Assert.Equal(StartupException.AlreadyRunning, run.Code);
        Assert.Contains("Tutti Bot is already running.", run.Error);
        Assert.Equal(["host.lock"], Directory.GetFileSystemEntries(data.Path).Select(Path.GetFileName));
    }

    // Traces to: L2-073
    [Fact]
    public async Task With_several_bots_a_second_start_adds_no_host_and_no_sidecar()
    {
        await using var host = await TestHosting.StartAsync(On(0) with { SidecarScript = FakeSidecarControl.Script });
        await host.SignInAsync();
        await host.CreateBotAsync("Scout");
        await host.CreateBotAsync("Clerk");
        var sidecar = (await FakeSidecarControl.CallAsync(data.Path, "/")).GetProperty("pid").GetInt32();

        var run = await RunAsync("run", "--port", "0", "--sidecar", FakeSidecarControl.Script);

        Assert.Equal(StartupException.AlreadyRunning, run.Code);
        Assert.Equal(sidecar, (await FakeSidecarControl.CallAsync(data.Path, "/")).GetProperty("pid").GetInt32());
        Assert.False(File.Exists(ErrorFile));
    }

    // Traces to: L2-057
    [Fact]
    public async Task A_later_good_start_removes_the_startup_error()
    {
        using (var other = Listen("127.0.0.1"))
        {
            await Assert.ThrowsAsync<StartupException>(() => RunningHost.StartAsync(data.Path, settings: On(PortOf(other))));
        }

        Assert.True(File.Exists(ErrorFile));

        await using var host = await RunningHost.StartAsync(data.Path);

        Assert.False(File.Exists(ErrorFile));
    }
}
