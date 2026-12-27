using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TuttiBot.Host.Background;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class BuiltHostTests : HostTest
{
    // Traces to: L2-073
    [Fact]
    public async Task The_built_host_works_in_hosted_services_and_serves_the_UI_and_its_API()
    {
        using var ui = new TempFolder();
        await File.WriteAllTextAsync(Path.Combine(ui.Path, "index.html"), "<app-root></app-root>");
        var settings = new HostSettings { DataFolder = Folder.Path, Port = 0, UiFolder = ui.Path };
        await using var host = await RunningHost.StartAsync(Folder.Path, Tutti, settings: settings);
        await host.SignInAsync();

        var hosted = host.App.Services.GetServices<IHostedService>().Select(service => service.GetType()).ToList();
        Assert.Contains(typeof(BotRunner), hosted);
        Assert.Contains(typeof(EngineSenderService), hosted);
        Assert.Contains(typeof(SidecarSupervisor), hosted);
        Assert.Equal("<app-root></app-root>", await host.Client.GetStringAsync("/"));
        using var health = await host.Client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
    }

    // A release package puts the UI and the sidecar where the host looks by default.
    // Traces to: L2-073
    [Fact]
    public void A_host_without_arguments_takes_the_UI_and_the_sidecar_from_its_own_folder()
    {
        var settings = new HostSettings { DataFolder = Folder.Path };

        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "wwwroot"), settings.UiFolder);
        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "sidecar", "sidecar.js"), settings.SidecarScript);
    }
}
