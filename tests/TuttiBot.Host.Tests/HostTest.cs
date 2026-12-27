using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

/// <summary>A temporary data folder and a Tutti double of the test's own.</summary>
public abstract class HostTest : IAsyncLifetime
{
    protected TempFolder Folder { get; } = new();

    protected TuttiDoubleProcess Tutti { get; private set; } = null!;

    public async Task InitializeAsync() => Tutti = await TuttiDoubleProcess.StartAsync();

    public async Task DisposeAsync()
    {
        await Tutti.DisposeAsync();
        Folder.Dispose();
    }

    protected async Task<RunningHost> SignedInAsync(Application.ICrashPoint? crash = null)
    {
        var host = await RunningHost.StartAsync(Folder.Path, Tutti, crash);
        await host.SignInAsync();
        return host;
    }
}
