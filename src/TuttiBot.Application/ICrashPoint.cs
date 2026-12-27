namespace TuttiBot.Application;

/// <summary>Called at each boundary where a stop must lose and repeat nothing (L2-062). Only tests act on it.</summary>
public interface ICrashPoint
{
    void Reach(string name);
}
