namespace TuttiBot.Infrastructure.Data;

/// <summary>Held by the one host that uses a data folder.</summary>
public sealed class InstanceLock : IDisposable
{
    private readonly FileStream file;

    private InstanceLock(FileStream file) => this.file = file;

    public static InstanceLock? TryAcquire(string folder)
    {
        try
        {
            return new InstanceLock(new FileStream(
                System.IO.Path.Combine(folder, "host.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None));
        }
        catch (IOException)
        {
            return null;
        }
    }

    public void Dispose() => file.Dispose();
}
