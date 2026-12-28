using System.Net;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using TuttiBot.Domain.Actions;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Testing;

namespace TuttiBot.TestHost;

/// <summary>A second loopback address for the tests' controls. The product host has no such route.</summary>
public sealed class ControlServer : IAsyncDisposable
{
    private readonly WebApplication app;

    private ControlServer(WebApplication app) => this.app = app;

    public string Url => app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();

    public static async Task<ControlServer> StartAsync(RunningHost host, List<BotAction> executed)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0));
        var app = builder.Build();
        app.MapPost("/test/link", () => Results.Ok(new { link = host.SignInLink() }));
        app.MapPost("/test/clock", (ClockJump jump) =>
        {
            host.Clock.Advance(TimeSpan.FromSeconds(jump.Seconds));
            return Results.Ok();
        });
        var database = host.App.Services.GetRequiredService<Database>();
        app.MapPost("/test/chat", (ChatSeed seed) =>
        {
            ChatSeeder.Fill(database, seed.BotId, seed.Count);
            return Results.Ok();
        });
        app.MapPost("/test/sql", (SqlCommand command) => Results.Ok(database.Execute(command.Sql)));
        app.MapPost("/test/executed", () =>
        {
            // The host may add to it meanwhile.
            lock (executed)
            {
                return Results.Ok(executed.Select(action => new { action.Kind, action.Values }).ToList());
            }
        });
        await app.StartAsync();
        return new ControlServer(app);
    }

    public async ValueTask DisposeAsync() => await app.DisposeAsync();
}
