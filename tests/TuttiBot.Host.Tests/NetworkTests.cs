using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Infrastructure.Channels;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class NetworkTests : HostTest
{
    // Traces to: L2-053
    [Fact]
    public async Task A_run_connects_only_to_loopback_doubles_and_the_folder_is_owner_only()
    {
        var folder = Path.Combine(Folder.Path, "data");
        Directory.CreateDirectory(folder);
        if (!OperatingSystem.IsWindows())
        {
            // A folder that others could read, as an earlier version or a copy may have left it.
            File.SetUnixFileMode(folder, (UnixFileMode)Convert.ToInt32("755", 8));
        }

        using var watch = new ConnectionWatch();
        await using (var host = await StartAsync(folder))
        {
            var bot = await host.CreateBotAsync();
            await host.SendAsync(bot, "Hello");
            await host.TranscriptAsync(bot, messages => messages.Count == 2);
            await Poll.UntilAsync(() => host.App.Services.GetRequiredService<SidecarSession>().Port != 0);
        }

        Assert.Contains(watch.Connected, to => to.Port == Tutti.Url.Port);
        Assert.All(watch.Connected, to => Assert.True(IPAddress.IsLoopback(to.Address), $"Connected to {to}"));
        Assert.All(watch.LookedUp, name => Assert.Contains(name, new[] { "localhost", "127.0.0.1", "::1", Dns.GetHostName() }));
        AssertOwnerOnly(folder);
    }

    // Traces to: L2-049
    [Fact]
    public async Task No_port_of_the_product_answers_from_the_network()
    {
        await using var host = await StartAsync(Path.Combine(Folder.Path, "data"));
        var session = host.App.Services.GetRequiredService<SidecarSession>();
        await Poll.UntilAsync(() => session.Port != 0);

        // The UI, Tutti's callbacks and the sidecar's events share the first; the sidecar listens on the second.
        foreach (var port in new[] { host.Url.Port, session.Port })
        {
            var listening = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Where(end => end.Port == port).ToList();
            Assert.NotEmpty(listening);
            Assert.All(listening, end => Assert.True(IPAddress.IsLoopback(end.Address), $"{end} is open to the network"));
            foreach (var own in OnTheNetwork())
            {
                using var client = new TcpClient(own.AddressFamily);
                await Assert.ThrowsAnyAsync<SocketException>(() => client.ConnectAsync(own, port));
            }
        }
    }

    // Traces to: L2-053
    [Theory]
    [InlineData("InterNetwork:16:{31,144,192,0,2,1,0,0,0,0,0,0,0,0}", "192.0.2.1:8080")]
    [InlineData("InterNetwork:16:{0,80,127,0,0,1,0,0,0,0,0,0,0,0}", "127.0.0.1:80")]
    public void The_watch_reads_an_address(string printed, string expected) =>
        Assert.Equal(expected, ConnectionWatch.Parse(printed).ToString());

    /// <summary>This computer's addresses that others on its network can reach.</summary>
    private static IEnumerable<IPAddress> OnTheNetwork() => NetworkInterface.GetAllNetworkInterfaces()
        .Where(link => link.OperationalStatus == OperationalStatus.Up)
        .SelectMany(link => link.GetIPProperties().UnicastAddresses)
        .Select(address => address.Address)
        .Where(address => address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(address));

    private static void AssertOwnerOnly(string folder)
    {
        if (!OperatingSystem.IsWindows())
        {
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute, File.GetUnixFileMode(folder));
            return;
        }

        var rules = new DirectoryInfo(folder).GetAccessControl().GetAccessRules(true, true, typeof(SecurityIdentifier));
        using var identity = WindowsIdentity.GetCurrent();
        Assert.Equal(identity.User, Assert.Single(rules.Cast<FileSystemAccessRule>()).IdentityReference);
    }

    private async Task<RunningHost> StartAsync(string folder)
    {
        var host = await RunningHost.StartAsync(folder, Tutti, settings: new()
        {
            DataFolder = folder,
            Port = 0,
            PollInterval = TimeSpan.FromMilliseconds(50),
            SidecarScript = Path.Combine(Repository.Root, "src", "whatsapp-sidecar", "dist", "sidecar.js"),
        });
        await host.SignInAsync();
        return host;
    }
}
