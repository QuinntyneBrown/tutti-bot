using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Host;
using TuttiBot.Infrastructure.Email;

namespace TuttiBot.Testing;

/// <summary>A signed-in host that mails through a fake server and trusts its certificate.</summary>
public static class MailHost
{
    public const string Password = "synthetic-mail-password";

    public static async Task<RunningHost> StartAsync(
        string folder, TuttiDoubleProcess tutti, FakeSmtpProcess? smtp = null, ICrashPoint? crash = null)
    {
        var roots = new MailRoots();
        if (smtp is not null)
        {
            roots.Extra.Add(smtp.Certificate);
        }

        var settings = new HostSettings { DataFolder = folder, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) };
        var host = await TestHosting.StartAsync(settings, tutti.Url, tutti.Token, crash, services => services.AddSingleton(roots));
        await host.SignInAsync();
        await SaveAsync(host, smtp?.Port ?? 587);
        return host;
    }

    public static async Task SaveAsync(RunningHost host, int port) => (await host.Client.PutAsJsonAsync(
        "/api/settings/email",
        new { server = "localhost", port, user = "bot@example.com", password = Password, ownerAddress = "ana@example.com" }))
        .EnsureSuccessStatusCode();
}
