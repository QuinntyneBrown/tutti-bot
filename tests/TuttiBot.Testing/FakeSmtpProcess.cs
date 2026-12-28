using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace TuttiBot.Testing;

/// <summary>The repository's fake mail server on a free loopback port. No computer trusts its certificate.</summary>
public sealed class FakeSmtpProcess : IAsyncDisposable
{
    private readonly Process process;

    private FakeSmtpProcess(Process process, int port, X509Certificate2 certificate) =>
        (this.process, Port, Certificate) = (process, port, certificate);

    public int Port { get; }

    public X509Certificate2 Certificate { get; }

    /// <param name="security">How TLS is offered: <c>tls</c>, <c>starttls</c> or <c>none</c>.</param>
    /// <param name="name">The name its certificate is made for.</param>
    /// <param name="silent">It keeps each message and never says so.</param>
    public static async Task<FakeSmtpProcess> StartAsync(string security = "starttls", string name = "localhost", bool silent = false)
    {
        var script = Path.Combine(Repository.Root, "tests", "fakes", "run-fake-smtp.mjs");
        var process = Process.Start(new ProcessStartInfo("node", [script, JsonSerializer.Serialize(new { security, name, silent })])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
        })!;
        var said = await ReadAsync(process);
        return new(process, said.GetProperty("port").GetInt32(), X509Certificate2.CreateFromPem(said.GetProperty("certificate").GetString()));
    }

    /// <summary>What it was sent: <c>from</c>, <c>to</c>, the <c>user</c> that signed in and the raw <c>data</c>.</summary>
    public async Task<IReadOnlyList<JsonElement>> MessagesAsync()
    {
        await process.StandardInput.WriteLineAsync();
        return [.. (await ReadAsync(process)).EnumerateArray()];
    }

    public async ValueTask DisposeAsync()
    {
        process.StandardInput.Close();
        await process.WaitForExitAsync();
        process.Dispose();
        Certificate.Dispose();
    }

    private static async Task<JsonElement> ReadAsync(Process process) => JsonSerializer.Deserialize<JsonElement>(
        await process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(30)) ?? throw new InvalidOperationException("The fake mail server stopped."));
}
