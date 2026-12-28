namespace TuttiBot.Architecture.Tests;

public sealed class OutboundMailTests
{
    // Traces to: L2-048
    [Fact]
    public void Nothing_reads_a_mailbox() => Assert.All(SourceFiles.All("src"), file =>
    {
        var text = File.ReadAllText(file);
        Assert.All(new[] { "MailKit.Net.Imap", "MailKit.Net.Pop3", "ImapClient", "Pop3Client" }, client =>
            Assert.False(text.Contains(client, StringComparison.Ordinal), $"{file} holds {client}"));
    });
}
