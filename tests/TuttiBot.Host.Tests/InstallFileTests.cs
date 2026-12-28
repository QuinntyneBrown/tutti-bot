using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class InstallFileTests
{
    // Traces to: L2-056
    [Theory]
    [InlineData("""{ "node": "/opt/node 22/bin/node" }""", "/opt/node 22/bin/node")]
    [InlineData("{", "node")]
    [InlineData("{}", "node")]
    [InlineData(null, "node")]
    public void The_sidecar_starts_with_the_Node_that_the_installer_checked(string? written, string node)
    {
        using var folder = new TempFolder();
        if (written is not null)
        {
            File.WriteAllText(Path.Combine(folder.Path, InstallFile.Name), written);
        }

        Assert.Equal(node, InstallFile.NodePath(folder.Path));
    }
}
