namespace TuttiBot.Application.Channels;

/// <summary>Conditions of the whole host that the owner was told of outside this app.</summary>
public interface ISystemNoticeStore
{
    /// <summary>The kinds that were told and have not ended.</summary>
    IReadOnlyList<string> Open();

    /// <summary>Saves the notice with its delivery on the channel the owner chose; nothing without one.</summary>
    void Raise(string kind, string text);

    void End(string kind);
}
