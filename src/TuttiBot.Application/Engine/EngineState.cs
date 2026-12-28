namespace TuttiBot.Application.Engine;

public enum EngineState
{
    Unknown,
    Connected,
    Unreachable,
    TokenRejected,
    NotConfigured,
    CertificateNotTrusted,
}
