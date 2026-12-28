using System.Net;
using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Connections;
using TuttiBot.Application;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Wake;
using TuttiBot.Host.Security;
using TuttiBot.Host.Ui;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Infrastructure.Embeddings;
using TuttiBot.Infrastructure.Secrets;

namespace TuttiBot.Host;

/// <summary>Composes the one host process. Tests replace outside adapters and keep every other part real.</summary>
public static class TuttiBotHost
{
    /// <summary>Takes the data folder, brings the database up to date and starts listening on loopback.</summary>
    public static async Task<WebApplication> StartAsync(HostSettings options, Action<IServiceCollection>? replace = null)
    {
        var folder = new DataFolder(Path.GetFullPath(options.DataFolder));
        folder.Create();
        var held = InstanceLock.TryAcquire(folder.Path)
            ?? throw new StartupException(StartupException.AlreadyRunning, "Tutti Bot is already running.");
        WebApplication? app = null;
        try
        {
            // Some systems let loopback be bound while another program holds the port on every address.
            if (options.Port != 0 && PortBinder.IsHeld(options.Port))
            {
                throw PortTaken(folder, options.Port);
            }

            app = Build(options, folder, replace);
            app.Services.GetRequiredService<MigrationRunner>().Run();
            app.Services.GetRequiredService<WakeQueue>().Reload(app.Services.GetRequiredService<IWakeStore>());
            app.Services.GetRequiredService<ApprovalExpiry>().Run();
            app.Services.GetRequiredService<ApprovalService>().Resume();
            app.Lifetime.ApplicationStopped.Register(held.Dispose);
            await app.StartAsync();
            StartupError.Clear(folder.Path);
            return app;
        }
        catch (IOException taken) when (taken.InnerException is AddressInUseException)
        {
            await DisposeAsync(app, held);
            throw PortTaken(folder, options.Port);
        }
        catch
        {
            await DisposeAsync(app, held);
            throw;
        }
    }

    private static StartupException PortTaken(DataFolder folder, int port)
    {
        var message = $"Port {port} is in use by another program.";
        new StartupError("port-taken", message).Write(folder.Path);
        return new StartupException(StartupException.PortTaken, message);
    }

    private static async Task DisposeAsync(WebApplication? app, InstanceLock held)
    {
        if (app is not null)
        {
            await app.DisposeAsync();
        }

        held.Dispose();
    }

    private static WebApplication Build(HostSettings options, DataFolder folder, Action<IServiceCollection>? replace)
    {
        var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions { ContentRootPath = AppContext.BaseDirectory });
        builder.Logging.AddSimpleConsole().SetMinimumLevel(LogLevel.Information)
            .AddFilter("Microsoft", LogLevel.Warning);
        builder.Services.Configure<Microsoft.Extensions.Logging.Console.ConsoleLoggerOptions>(
            console => console.LogToStandardErrorThreshold = LogLevel.Trace);
        // Only these endpoints exist: no configuration file or variable can add one that is not loopback.
        builder.WebHost.UseKestrelCore().ConfigureKestrel(kestrel =>
        {
            kestrel.Limits.MaxRequestBodySize = BodyLimits.Default;
            kestrel.AddServerHeader = false;
            if (options.Port == 0)
            {
                kestrel.Listen(IPAddress.Loopback, 0);
            }
            else
            {
                kestrel.ListenLocalhost(options.Port);
            }
        });
        builder.Services.AddRoutingCore();
        builder.Services.AddProblemDetails();
        // Without it a body that is no JSON answers 400 and no word about why.
        builder.Services.Configure<RouteHandlerOptions>(routes => routes.ThrowOnBadRequest = true);
        builder.Services.ConfigureHttpJsonOptions(json => json.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.AddSingleton(options);
        builder.Services.AddSingleton(folder);
        builder.Services.AddSingleton(new EmbeddingFiles(options.ModelFolder));
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ICrashPoint, NoCrashPoint>();
        builder.Services.AddSingleton<ISecretStore, UnavailableSecretStore>();
        foreach (var module in Modules<IServiceModule>())
        {
            module.AddServices(builder.Services);
        }

        replace?.Invoke(builder.Services);

        var app = builder.Build();
        app.UseMiddleware<SecurityHeaders>();
        app.UseMiddleware<HostGuard>();
        app.UseExceptionHandler();
        app.UseMiddleware<RefusedValues>();
        app.UseRouting();
        app.UseMiddleware<SessionGuard>();
        app.UseEndpoints(routes =>
        {
            foreach (var module in Modules<IEndpointModule>())
            {
                module.MapEndpoints(routes);
            }
        });
        app.UseMiddleware<UiFiles>();
        return app;
    }

    private static IEnumerable<T> Modules<T>() =>
        new[] { typeof(IServiceModule).Assembly, typeof(DataModule).Assembly, Assembly.GetExecutingAssembly() }
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false } && typeof(T).IsAssignableFrom(type))
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(type => (T)Activator.CreateInstance(type)!);
}
