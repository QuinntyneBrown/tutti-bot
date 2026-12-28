using MailKit.Security;
using TuttiBot.Infrastructure.Email;

namespace TuttiBot.Infrastructure.Tests;

public sealed class SmtpMailSenderTests
{
    // Traces to: L2-048
    [Theory]
    [InlineData(465, SecureSocketOptions.SslOnConnect)]
    [InlineData(587, SecureSocketOptions.StartTls)]
    [InlineData(25, SecureSocketOptions.StartTls)]
    [InlineData(2525, SecureSocketOptions.StartTls)]
    public void Every_port_requires_TLS(int port, SecureSocketOptions expected) =>
        Assert.Equal(expected, SmtpMailSender.SecurityOf(port));
}
