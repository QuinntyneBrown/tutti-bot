using System.Text.Json;

namespace TuttiBot.Host.Security;

/// <summary>Reads JSON that a route checks before it is bound to a type.</summary>
public static class JsonBody
{
    /// <exception cref="BadHttpRequestException">The body is no JSON or not of this shape.</exception>
    public static T? Read<T>(ReadOnlySpan<byte> body)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(body, JsonSerializerOptions.Web);
        }
        catch (JsonException unread)
        {
            throw new BadHttpRequestException("The body is no JSON of the expected shape.", unread);
        }
    }

    public static async Task<byte[]> BytesAsync(HttpRequest request)
    {
        using var raw = new MemoryStream();
        await request.Body.CopyToAsync(raw, request.HttpContext.RequestAborted);
        return raw.ToArray();
    }
}
