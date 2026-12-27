namespace TuttiBot.Application.Channels;

public sealed class SidecarUnavailableException(string message, Exception? inner = null) : Exception(message, inner);
