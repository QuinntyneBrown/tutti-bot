using System.Text.Json;
using TuttiBot.Infrastructure.Processes;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class ProcessRunnerTests : IDisposable
{
    private readonly TempFolder folder = new();

    public void Dispose() => folder.Dispose();

    // Traces to: L2-054
    [Fact]
    public async Task A_folder_name_with_shell_syntax_reaches_the_process_as_one_argument()
    {
        var odd = Path.Combine(folder.Path, "a b; $(echo synthetic) & 'c' %PATH%");
        Directory.CreateDirectory(odd);
        var script = Path.Combine(odd, "arguments.mjs");
        await File.WriteAllTextAsync(script, "console.log(JSON.stringify(process.argv.slice(2)));");

        using var process = ProcessRunner.StartChild("node", script, odd, "$HOME `echo synthetic`");
        var said = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        Assert.Equal([odd, "$HOME `echo synthetic`"], JsonSerializer.Deserialize<string[]>(said)!);
    }

    // Traces to: L2-054
    [Theory]
    [InlineData("file:///etc/hosts")]
    [InlineData("synthetic-scheme:run")]
    public void Only_a_web_address_is_opened(string address) =>
        Assert.Throws<ArgumentException>(() => ProcessRunner.OpenInBrowser(new Uri(address)));
}
