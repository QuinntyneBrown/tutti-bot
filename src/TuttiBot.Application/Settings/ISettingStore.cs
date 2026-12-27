namespace TuttiBot.Application.Settings;

public interface ISettingStore
{
    string? Get(string key);

    void Set(string key, string value);
}
