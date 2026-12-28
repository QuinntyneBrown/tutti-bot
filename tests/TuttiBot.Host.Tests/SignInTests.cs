using System.IO.Pipes;
using System.Net;
using System.Net.Http.Json;
using TuttiBot.Host.Security;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class SignInTests : HostTest
{
    // Traces to: L2-049
    [Fact]
    public async Task A_link_starts_one_session_and_lasts_60_seconds()
    {
        await using var host = await RunningHost.StartAsync(Folder.Path);
        var link = new Uri(host.SignInLink()).PathAndQuery;

        using var first = await host.Client.GetAsync(link);
        using var again = await host.Client.GetAsync(link);
        var late = new Uri(host.SignInLink()).PathAndQuery;
        host.Clock.Advance(TimeSpan.FromSeconds(61));
        using var expired = await host.Client.GetAsync(late);

        Assert.StartsWith("/sign-in?next=setup#token=", first.Headers.Location!.OriginalString);
        var cookie = first.Headers.GetValues("Set-Cookie").Single();
        Assert.Contains("httponly", cookie);
        Assert.Contains("samesite=strict", cookie);
        Assert.Equal("/sign-in#used", again.Headers.Location!.OriginalString);
        Assert.Equal("/sign-in#late", expired.Headers.Location!.OriginalString);
    }

    // Traces to: L2-049
    [Theory]
    [InlineData("/api/bots")]
    [InlineData("/api/events")]
    [InlineData("/api/health")]
    [InlineData("/api/session")]
    public async Task Every_API_route_needs_the_cookie_and_the_token(string route)
    {
        await using var host = await SignedInAsync();
        using var anonymous = new HttpClient { BaseAddress = host.Url };
        using var cookieOnly = new HttpRequestMessage(HttpMethod.Get, route);
        cookieOnly.Headers.Add("Cookie", host.Client.DefaultRequestHeaders.GetValues("Cookie"));

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.GetAsync(route)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.SendAsync(cookieOnly)).StatusCode);
    }

    // Traces to: L2-049
    [Fact]
    public async Task A_session_ends_after_12_hours_without_use()
    {
        await using var host = await SignedInAsync();
        host.Clock.Advance(TimeSpan.FromHours(11));
        Assert.Equal(HttpStatusCode.OK, (await host.Client.GetAsync("/api/session")).StatusCode);

        host.Clock.Advance(TimeSpan.FromHours(13));

        Assert.Equal(HttpStatusCode.Unauthorized, (await host.Client.GetAsync("/api/session")).StatusCode);
    }

    // Traces to: L2-049
    [Theory]
    [InlineData("evil.example:{port}", null)]
    [InlineData(null, "http://evil.example")]
    [InlineData(null, "http://127.0.0.1:1")]
    public async Task Another_host_or_origin_is_refused(string? name, string? origin)
    {
        await using var host = await SignedInAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/session");
        request.Headers.Host = name?.Replace("{port}", $"{host.Url.Port}");
        if (origin is not null)
        {
            request.Headers.Add("Origin", origin);
        }

        Assert.Equal(HttpStatusCode.Forbidden, (await host.Client.SendAsync(request)).StatusCode);
    }

    // Traces to: L2-049
    [Fact]
    public async Task The_host_listens_on_loopback_only_and_sends_the_security_headers()
    {
        await using var host = await SignedInAsync();
        using var response = await host.Client.GetAsync("/api/session");

        Assert.Equal("127.0.0.1", host.Url.Host);
        Assert.Contains("frame-ancestors 'none'", response.Headers.GetValues("Content-Security-Policy").Single());
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    // Traces to: L2-049
    [Fact]
    public async Task The_open_command_of_the_same_user_gets_a_link_over_the_pipe()
    {
        await using var host = await SignedInAsync();
        await using var pipe = new NamedPipeClientStream(
            ".", PipeName.For(Folder.Path), PipeDirection.In, PipeOptions.CurrentUserOnly);
        await pipe.ConnectAsync(5000);
        using var reader = new StreamReader(pipe);

        var link = await reader.ReadLineAsync();

        Assert.StartsWith($"{host.Url}api/auth/link?code=", link);
    }

    // Traces to: L2-001
    [Fact]
    public async Task A_refused_bot_names_its_field()
    {
        await using var host = await SignedInAsync();
        await host.CreateBotAsync("Scout");

        using var same = await host.Client.PostAsJsonAsync("/api/bots", new { name = "SCOUT", purpose = "Again" });
        using var empty = await host.Client.PostAsJsonAsync("/api/bots", new { name = "", purpose = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, same.StatusCode);
        Assert.Contains("\"name\"", await same.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
    }
}
