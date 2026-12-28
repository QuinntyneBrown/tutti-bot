using System.Security.Cryptography;
using TuttiBot.Application.Channels;
using TuttiBot.Application.Secrets;
using TuttiBot.Host.Security;
using TuttiBot.Infrastructure.Channels;
using TuttiBot.Infrastructure.Data;

namespace TuttiBot.Host.Background;

/// <summary>Starts the sidecar once the host listens, and starts it again whenever it exits.</summary>
public sealed partial class SidecarSupervisor(
    HostSettings settings,
    DataFolder folder,
    HostAddress address,
    ISecretStore secrets,
    SidecarSession session,
    WhatsAppState whatsApp,
    IWhatsAppSidecar client,
    TimeProvider time,
    IHostApplicationLifetime lifetime,
    ILogger<SidecarSupervisor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // A build without the sidecar runs without WhatsApp.
        if (!File.Exists(settings.SidecarScript))
        {
            return;
        }

        var listening = new TaskCompletionSource();
        await using var registration = lifetime.ApplicationStarted.Register(listening.SetResult);
        await listening.Task.WaitAsync(stoppingToken);
        var delay = new RestartDelay();
        var refused = false;
        while (!stoppingToken.IsCancellationRequested)
        {
            var began = time.GetTimestamp();
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (SecretStoreUnavailableException unavailable)
            {
                // It may be unlocked later.
                if (!refused)
                {
                    LogNoStore(logger, unavailable.Message);
                }

                refused = true;
                await Task.Delay(TimeSpan.FromSeconds(10), time, stoppingToken);
                continue;
            }
            catch (Exception failure)
            {
                LogFailed(logger, failure);
            }

            var rest = delay.After(time.GetElapsedTime(began));
            whatsApp.WillRestart(time.GetUtcNow() + rest);
            await session.RestAsync(rest, time, stoppingToken);
        }
    }

    private async Task RunOnceAsync(CancellationToken stopping)
    {
        var key = secrets.Get(SecretNames.WhatsAppStateKey);
        if (key is null)
        {
            key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            secrets.Set(SecretNames.WhatsAppStateKey, key);
        }

        var start = new SidecarStart(1, session.Begin(), key, address.Url, Path.Combine(folder.Path, "whatsapp"));
        try
        {
            await using var sidecar = await SidecarProcess.StartAsync(
                settings.NodePath, settings.SidecarScript, start, stopping);
            session.Listening(sidecar.Port);
            whatsApp.WillRestart(null);
            // The sidecar reports each change; until the first one it is not connected.
            if (whatsApp.State == "notRunning")
            {
                whatsApp.Is("disconnected");
            }

            using var monitor = CancellationTokenSource.CreateLinkedTokenSource(stopping);
            var exited = sidecar.WaitForExitAsync(stopping);
            try
            {
                await MonitorAsync(exited, monitor.Token);
            }
            finally
            {
                await monitor.CancelAsync();
            }
        }
        finally
        {
            session.End();
            whatsApp.Is("notRunning");
        }
    }

    private async Task MonitorAsync(Task exited, CancellationToken stopping)
    {
        var answered = time.GetUtcNow();
        while (!exited.IsCompleted)
        {
            var remaining = TimeSpan.FromMinutes(1) - (time.GetUtcNow() - answered);
            var delay = remaining > TimeSpan.Zero && remaining < TimeSpan.FromSeconds(10) ? remaining : TimeSpan.FromSeconds(10);
            var due = Task.Delay(delay, time, stopping);
            if (await Task.WhenAny(exited, due) == exited)
            {
                break;
            }

            stopping.ThrowIfCancellationRequested();
            if (!whatsApp.Linked)
            {
                answered = time.GetUtcNow();
                continue;
            }

            remaining = TimeSpan.FromMinutes(1) - (time.GetUtcNow() - answered);
            if (remaining <= TimeSpan.Zero && whatsApp.State == "connected")
            {
                whatsApp.Is("disconnected");
            }

            using var timeout = new CancellationTokenSource(
                remaining > TimeSpan.Zero && remaining < TimeSpan.FromSeconds(5) ? remaining : TimeSpan.FromSeconds(5), time);
            using var probe = CancellationTokenSource.CreateLinkedTokenSource(stopping, timeout.Token);
            var before = whatsApp.State;
            var state = await client.StatusAsync(probe.Token);
            if (state is "connected" or "disconnected")
            {
                answered = time.GetUtcNow();
                if (before != state && before == whatsApp.State && whatsApp.Linked)
                {
                    whatsApp.Is(state);
                }
            }
            else if (time.GetUtcNow() - answered >= TimeSpan.FromMinutes(1) && whatsApp.State == "connected")
            {
                whatsApp.Is("disconnected");
            }
        }

        await exited;
    }

    [LoggerMessage(1, LogLevel.Warning, "The credential store cannot be used, so WhatsApp is off: {Reason}")]
    private static partial void LogNoStore(ILogger logger, string reason);

    [LoggerMessage(2, LogLevel.Error, "The WhatsApp sidecar failed and will be started again")]
    private static partial void LogFailed(ILogger logger, Exception failure);
}
