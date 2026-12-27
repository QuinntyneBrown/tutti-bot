using System.IO.Pipes;
using TuttiBot.Infrastructure.Data;

namespace TuttiBot.Host.Security;

/// <summary>Gives a fresh sign-in link to a command of the same user (ADR 0021).</summary>
public sealed partial class SignInPipe(DataFolder folder, SignInLinks links, ILogger<SignInPipe> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var pipe = new NamedPipeServerStream(
                    PipeName.For(folder.Path), PipeDirection.Out, 1, PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                await pipe.WaitForConnectionAsync(stoppingToken);
                await using var writer = new StreamWriter(pipe);
                await writer.WriteLineAsync(links.Create().AsMemory(), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (IOException failure)
            {
                LogPipe(logger, failure.Message);
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    [LoggerMessage(1, LogLevel.Warning, "The sign-in pipe failed: {Reason}")]
    private static partial void LogPipe(ILogger logger, string reason);
}
