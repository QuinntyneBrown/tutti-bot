using System.Text.RegularExpressions;

namespace TuttiBot.Architecture.Tests;

public sealed partial class SourceTests
{
    // Traces to: L2-073
    [Fact]
    public void Each_file_declares_one_type()
    {
        var crowded = SourceFiles.All("src", "tests")
            .Where(file => Declaration().Count(File.ReadAllText(file)) > 1)
            .Select(Path.GetFileName);

        Assert.Empty(crowded);
    }

    // A type declared at the start of a line or one level in; nested types sit deeper.
    [GeneratedRegex(@"^(?:(?:public|internal|sealed|static|abstract|partial|readonly) )*(?:class|record|struct|interface|enum) \w", RegexOptions.Multiline)]
    private static partial Regex Declaration();
}
