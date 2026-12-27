using System.Text.Json;
using TuttiBot.Application.Changes;

namespace TuttiBot.Host.Features.Events;

/// <summary>Server-sent events: what changed, and a heartbeat every 5 s so that the UI knows the host is there.</summary>
public sealed class EventEndpoints : IEndpointModule
{
    private static readonly TimeSpan Heartbeat = TimeSpan.FromSeconds(5);

    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/events", async (HttpContext context, ChangeFeed feed, IHostApplicationLifetime lifetime) =>
        {
            using var ending = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted, lifetime.ApplicationStopping);
            var changes = feed.Subscribe();
            try
            {
                context.Response.ContentType = "text/event-stream";
                await context.Response.WriteAsync("event: heartbeat\ndata: {}\n\n", ending.Token);
                await context.Response.Body.FlushAsync(ending.Token);
                var next = changes.Reader.ReadAsync(ending.Token).AsTask();
                while (true)
                {
                    var first = await Task.WhenAny(next, Task.Delay(Heartbeat, ending.Token));
                    ending.Token.ThrowIfCancellationRequested();
                    var text = "event: heartbeat\ndata: {}\n\n";
                    if (first == next)
                    {
                        text = $"event: changed\ndata: {JsonSerializer.Serialize(await next, JsonSerializerOptions.Web)}\n\n";
                        next = changes.Reader.ReadAsync(ending.Token).AsTask();
                    }

                    await context.Response.WriteAsync(text, ending.Token);
                    await context.Response.Body.FlushAsync(ending.Token);
                }
            }
            catch (OperationCanceledException)
            {
                // The browser left or the host is stopping.
            }
            finally
            {
                feed.Unsubscribe(changes);
            }
        });
}
