namespace TuttiBot.Application.Secrets;

public sealed class SecretStoreUnavailableException(string message) : Exception(message);
