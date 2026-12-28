// The host with its doubles, for the browser journeys and the demo. It prints one JSON line with its address,
// a sign-in link and a control address, and stops when its standard input closes.
//
//   --data <folder>  --tutti <url>  --token <token>  [--port <port>]  [--ui <folder>]
using System.Text.Json;
using TuttiBot.Domain.Actions;
using TuttiBot.Host;
using TuttiBot.Testing;
using TuttiBot.TestHost;

string? Value(string name) => Array.IndexOf(args, name) is var at && at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
string Required(string name) => Value(name) ?? throw new ArgumentException($"{name} is required.");

var data = Required("--data");
var settings = new HostSettings
{
    DataFolder = data,
    Port = int.Parse(Value("--port") ?? "0", System.Globalization.CultureInfo.InvariantCulture),
    PollInterval = TimeSpan.FromMilliseconds(100),
};
if (Value("--ui") is { } ui)
{
    settings = settings with { UiFolder = Path.GetFullPath(ui) };
}

// Kinds whose real handler does not exist yet only record what they are given.
var executed = new List<BotAction>();
await using var host = await TestHosting.StartAsync(settings, new Uri(Required("--tutti")), Required("--token"), replace: services =>
    services.AddRecordingAction("email.send", executed));
await using var control = await ControlServer.StartAsync(host, executed);
Console.WriteLine(JsonSerializer.Serialize(new { url = host.Url.ToString().TrimEnd('/'), link = host.SignInLink(), control = control.Url }));
while (await Console.In.ReadLineAsync() is not null)
{
}
