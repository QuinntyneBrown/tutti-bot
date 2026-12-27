using System.Diagnostics;
using System.Text.Json;

namespace TuttiBot.Infrastructure.Channels;

/// <summary>One run of the sidecar, started with no shell. It ends when its standard input closes.</summary>
public sealed class SidecarProcess : IAsyncDisposable
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(30);
    private readonly Process process;

    private SidecarProcess(Process process, int port)
    {
        this.process = process;
        Port = port;
    }

    public int Port { get; }

    public static async Task<SidecarProcess> StartAsync(
        string node, string script, SidecarStart start, CancellationToken stopping)
    {
        var process = Process.Start(new ProcessStartInfo(node, [script])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        })!;
        try
        {
            await process.StandardInput.WriteLineAsync(JsonSerializer.Serialize(start, JsonSerializerOptions.Web));
            await process.StandardInput.FlushAsync(stopping);
            using var waiting = CancellationTokenSource.CreateLinkedTokenSource(stopping);
            waiting.CancelAfter(Patience);
            var ready = await process.StandardOutput.ReadLineAsync(waiting.Token)
                ?? throw new InvalidOperationException("The sidecar stopped before it was ready.");
            var port = JsonDocument.Parse(ready).RootElement.GetProperty("port").GetInt32();
            // Anything else it prints is read and dropped, so that it never blocks on a full pipe.
            _ = process.StandardOutput.BaseStream.CopyToAsync(Stream.Null, CancellationToken.None);
            return new SidecarProcess(process, port);
        }
        catch
        {
            await EndAsync(process);
            throw;
        }
    }

    public Task WaitForExitAsync(CancellationToken stopping) => process.WaitForExitAsync(stopping);

    public async ValueTask DisposeAsync() => await EndAsync(process);

    private static async Task EndAsync(Process process)
    {
        try
        {
            process.StandardInput.Close();
            using var grace = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await process.WaitForExitAsync(grace.Token);
        }
        catch (Exception failure) when (failure is OperationCanceledException or IOException)
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync(CancellationToken.None);
        }
        finally
        {
            process.Dispose();
        }
    }
}
