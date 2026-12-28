using System.Text.RegularExpressions;

namespace TuttiBot.Architecture.Tests;

public sealed partial class ShellFreeProcessTests
{
    // Traces to: L2-054
    [Fact]
    public void Only_ProcessRunner_starts_a_process_and_uses_no_shell()
    {
        var starting = SourceFiles.All("src").Where(file => Starts().IsMatch(File.ReadAllText(file))).ToList();

        Assert.Equal(["ProcessRunner.cs"], starting.Select(Path.GetFileName));
        Assert.DoesNotMatch(UsesShell(), File.ReadAllText(starting[0]));
    }

    // Traces to: L2-073
    [Fact]
    public void The_product_starts_only_the_sidecar_and_the_browser_and_no_agent()
    {
        var callers = SourceFiles.All("src").Where(file => File.ReadAllText(file).Contains("ProcessRunner.", StringComparison.Ordinal))
            .Select(Path.GetFileName).Order();

        Assert.Equal(["OpenCommand.cs", "SidecarProcess.cs"], callers);
    }

    // Traces to: L2-054, L2-073
    [Fact]
    public void The_sidecar_starts_no_process()
    {
        var folder = Path.Combine(TuttiBot.Testing.Repository.Root, "src", "whatsapp-sidecar", "src");

        Assert.All(Directory.EnumerateFiles(folder, "*.ts", SearchOption.AllDirectories), file =>
            Assert.DoesNotContain("child_process", File.ReadAllText(file)));
    }

    // Traces to: L2-054
    [Theory]
    [InlineData("Process.Start(link)")]
    [InlineData("new ProcessStartInfo(\"x\")")]
    [InlineData("new Process()")]
    [InlineData("[DllImport(\"libc\")] static extern int system(string c);")]
    public void A_planted_start_is_reported(string planted) => Assert.Matches(Starts(), planted);

    [GeneratedRegex(@"\bProcess\.Start\b|\bProcessStartInfo\b|new Process\b|\b(system|popen|execve|posix_spawn|CreateProcessW?|ShellExecute(Ex)?W?)\s*\(")]
    private static partial Regex Starts();

    [GeneratedRegex(@"UseShellExecute\s*=\s*true|cmd(\.exe)?""|/bin/(ba)?sh|powershell", RegexOptions.IgnoreCase)]
    private static partial Regex UsesShell();
}
