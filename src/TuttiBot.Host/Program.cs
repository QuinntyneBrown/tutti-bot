using TuttiBot.Host;
using TuttiBot.Host.Security;
using TuttiBot.Infrastructure.Data;

var command = args.Length > 0 && !args[0].StartsWith('-') ? args[0] : "run";
string? Value(string name) => Array.IndexOf(args, name) is var at && at >= 0 && at + 1 < args.Length ? args[at + 1] : null;

var options = new HostSettings { 
    DataFolder = Path.GetFullPath(Value("--data") ?? DataFolder.Default),
    NodePath = InstallFile.NodePath(AppContext.BaseDirectory),
};
if (Value("--port") is { } port)
{
    options = options with { Port = int.Parse(port, System.Globalization.CultureInfo.InvariantCulture) };
}

if (Value("--ui") is { } ui)
{
    options = options with { UiFolder = Path.GetFullPath(ui) };
}

if (Value("--sidecar") is { } sidecar)
{
    options = options with { SidecarScript = Path.GetFullPath(sidecar) };
}

if (Value("--model") is { } model)
{
    options = options with { ModelFolder = Path.GetFullPath(model) };
}

if (command == "open")
{
    return await OpenCommand.RunAsync(options.DataFolder, print: args.Contains("--print"));
}

if (command != "run")
{
    Console.Error.WriteLine("Usage: TuttiBot.Host [open [--print]] [--data <folder>] [--port <port>] [--ui <folder>] [--sidecar <script>] [--model <folder>]");
    return 1;
}

if (OperatingSystem.IsWindows() && args.Contains("--hidden"))
{
    ConsoleWindow.Hide();
}

try
{
    var app = await TuttiBotHost.StartAsync(options);
    var address = app.Services.GetRequiredService<HostAddress>().Url;
    Console.WriteLine($"Tutti Bot is listening on {address}. Run the open command to sign in.");
    await app.WaitForShutdownAsync();
    await app.DisposeAsync();
    return 0;
}
catch (StartupException refused)
{
    Console.Error.WriteLine(refused.Message);
    return refused.ExitCode;
}
