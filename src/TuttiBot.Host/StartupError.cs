using System.Text.Json;

namespace TuttiBot.Host;

/// <summary>Why the last start failed, kept in the data folder for <c>tutti-bot open</c>.</summary>
public sealed record StartupError(string Code, string Detail)
{
    private const string FileName = "startup-error.json";

    public void Write(string folder) =>
        File.WriteAllText(Path.Combine(folder, FileName), JsonSerializer.Serialize(this, JsonSerializerOptions.Web));

    public static StartupError? Read(string folder)
    {
        var file = Path.Combine(folder, FileName);
        try
        {
            return File.Exists(file)
                ? JsonSerializer.Deserialize<StartupError>(File.ReadAllText(file), JsonSerializerOptions.Web)
                : null;
        }
        catch (JsonException)
        {
            // A full disk or a killed process can leave the file empty or cut short.
            return new StartupError("unreadable", "The reason could not be read.");
        }
    }

    public static void Clear(string folder) => File.Delete(Path.Combine(folder, FileName));
}
