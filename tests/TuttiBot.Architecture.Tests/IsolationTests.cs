using System.Text.RegularExpressions;
using TuttiBot.Testing;

namespace TuttiBot.Architecture.Tests;

public sealed partial class IsolationTests
{
    private static readonly string[] Folders = ["tests", "tools/tests", "scripts", "src/whatsapp-sidecar/test"];

    // Traces to: L2-071
    [Fact]
    public void No_test_registers_a_service_or_reads_a_real_credential_store()
    {
        var reached = Folders
            .SelectMany(folder => Directory.EnumerateFiles(Path.Combine(Repository.Root, folder), "*", SearchOption.AllDirectories))
            .Where(file => Code().IsMatch(file) && !Built().IsMatch(file))
            // Not this file, which plants what it looks for, nor the scripts under test beside their tests.
            .Where(file => Path.GetFileName(file) != "IsolationTests.cs"
                && (!file.Contains("scripts") || file.EndsWith(".test.mjs", StringComparison.Ordinal)))
            .SelectMany(file => Outside(File.ReadAllText(file)).Select(what => $"{Path.GetFileName(file)}: {what}"));

        Assert.Empty(reached);
    }

    // Traces to: L2-071
    [Theory]
    [InlineData("Process.Start(\"launchctl\", \"bootstrap\")")]
    [InlineData("new ProcessStartInfo(\"schtasks\")")]
    [InlineData("spawn('systemctl', ['start'])")]
    [InlineData("services.AddWindowsService()")]
    [InlineData("new KeychainStore()")]
    [InlineData("new NativeCredentialApi()")]
    [InlineData("await fetch('https://tutti.example.com/api/jobs')")]
    [InlineData("client.GetAsync(\"http://192.168.1.20/\")")]
    [InlineData("server.listen(0, '0.0.0.0')")]
    [InlineData("server.listen(0)")]
    public void A_planted_reach_outside_is_reported(string planted) => Assert.Single(Outside(planted));

    // Traces to: L2-071
    [Theory]
    [InlineData("new KeychainStore(keychain.Path)")]
    [InlineData("await fetch('http://127.0.0.1:5000/x')")]
    [InlineData("server.listen(0, '127.0.0.1', resolve)")]
    public void What_stays_on_the_test_s_own_doubles_is_not(string planted) => Assert.Empty(Outside(planted));

    // Traces to: L2-071
    [Fact]
    public async Task Two_runs_at_once_share_no_folder_and_no_port()
    {
        using var first = new TempFolder();
        using var second = new TempFolder();
        await using var firstTutti = await TuttiDoubleProcess.StartAsync();
        await using var secondTutti = await TuttiDoubleProcess.StartAsync();
        await using var firstHost = await RunningHost.StartAsync(first.Path, firstTutti);
        await using var secondHost = await RunningHost.StartAsync(second.Path, secondTutti);

        Assert.StartsWith(Path.GetTempPath(), first.Path);
        Assert.NotEqual(first.Path, second.Path);
        Uri[] addresses = [firstTutti.Url, secondTutti.Url, firstHost.Url, secondHost.Url];
        Assert.Equal(4, addresses.Select(address => address.Port).Distinct().Count());
        Assert.All(addresses, address => Assert.True(address.IsLoopback));
    }

    // Traces to: L2-071
    [Fact]
    public async Task After_a_killed_run_the_next_one_takes_a_new_folder_and_port()
    {
        // What a killed run leaves behind: its folder, and its double still on its port.
        using var left = new TempFolder();
        await using var leftTutti = await TuttiDoubleProcess.StartAsync();
        await using var leftHost = await RunningHost.StartAsync(left.Path, leftTutti);

        using var folder = new TempFolder();
        await using var tutti = await TuttiDoubleProcess.StartAsync();
        await using var host = await RunningHost.StartAsync(folder.Path, tutti);
        await host.SignInAsync();
        var bot = await host.CreateBotAsync();
        await host.SendAsync(bot, "Still there?");

        await host.TranscriptAsync(bot, messages => messages.Any(m => m.Text == "Scripted reply to: Still there?"));
        Assert.NotEqual(leftHost.Url, host.Url);
    }

    private static IEnumerable<string> Outside(string source) => Reach().Matches(source).Select(match => match.Value);

    // A service registered, a real credential store opened, or an address that is not loopback called or served.
    [GeneratedRegex(
        """(?:\bStart|ProcessStartInfo|spawn(?:Sync)?|exec\w*)\(\s*["'](?:/\S*/)?(?:launchctl|schtasks|systemctl|sc|sc\.exe|New-Service|Register-ScheduledTask)["']"""
        + """|\.AddWindowsService\(|\.AddSystemd\(|new KeychainStore\(\s*\)|new NativeCredentialApi\("""
        + """|(?:fetch|Async|new HttpClient|connect)\(\s*["'`]https?://(?!127\.0\.0\.1|localhost|\[::1\])"""
        + """|\.listen\(\s*\w+\s*(?:\)|,\s*(?:["'](?!127\.0\.0\.1|::1)|\w))""")]
    private static partial Regex Reach();

    [GeneratedRegex(@"\.(?:cs|mjs|ts)$")]
    private static partial Regex Code();

    [GeneratedRegex(@"[\\/](?:bin|obj|node_modules)[\\/]")]
    private static partial Regex Built();
}
