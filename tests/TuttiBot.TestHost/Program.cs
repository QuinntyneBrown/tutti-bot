// The host with its doubles, for the browser journeys and the demo. It prints one JSON line with its address,
// a sign-in link and a control address, and stops when its standard input closes.
//
//   --data <folder>  --tutti <url>  --token <token>  [--port <port>]  [--ui <folder>]
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TuttiBot.Application.Email;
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
    SidecarScript = FakeSidecarControl.Script,
};
if (Value("--ui") is { } ui)
{
    settings = settings with { UiFolder = Path.GetFullPath(ui) };
}

// Email is only recorded, so no journey needs a mail server.
var executed = new List<BotAction>();
await using var host = await TestHosting.StartAsync(settings, new Uri(Required("--tutti")), Required("--token"), replace: services =>
    services.RemoveAll<IMailSender>().AddSingleton<IMailSender, JourneyMailSender>().RemoveEmail().AddRecordingAction(EmailSendKind.Name, executed));
await using var control = await ControlServer.StartAsync(host, executed);
Console.WriteLine(JsonSerializer.Serialize(new { url = host.Url.ToString().TrimEnd('/'), link = host.SignInLink(), control = control.Url }));
while (await Console.In.ReadLineAsync() is not null)
{
}
