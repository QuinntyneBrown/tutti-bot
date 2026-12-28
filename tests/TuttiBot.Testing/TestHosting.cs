using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using TuttiBot.Application;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Memory;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Host;

namespace TuttiBot.Testing;

/// <summary>Composes the real host with a test double behind each outside adapter.</summary>
public static class TestHosting
{
    public static async Task<RunningHost> StartAsync(
        HostSettings settings,
        Uri? tutti = null,
        string? token = null,
        ICrashPoint? crash = null,
        Action<IServiceCollection>? replace = null,
        bool acknowledged = true,
        FakeTimeProvider? clock = null)
    {
        var pump = new ClockPump(clock);
        var secrets = new InMemorySecretStore();
        // As in the computer's own store, it is the same after a restart.
        secrets.Set(SecretNames.CallbackMaster, "synthetic-callback-master");
        if (token is not null)
        {
            secrets.Set(SecretNames.TuttiToken, token);
        }

        try
        {
            var app = await TuttiBotHost.StartAsync(settings, services =>
            {
                services.AddSingleton<TimeProvider>(pump.Clock);
                services.AddSingleton<ISecretStore>(secrets);
                services.AddSingleton<IEmbeddingModel, FakeEmbeddingModel>();
                if (crash is not null)
                {
                    services.AddSingleton(crash);
                }

                replace?.Invoke(services);
            });
            if (tutti is not null)
            {
                app.Services.GetRequiredService<ISettingStore>().Set(SettingKeys.EngineAddress, tutti.ToString());
            }

            if (acknowledged)
            {
                app.Services.GetRequiredService<DataConsent>().Give();
            }

            return RunningHost.Around(app, pump);
        }
        catch
        {
            pump.Dispose();
            throw;
        }
    }
}
