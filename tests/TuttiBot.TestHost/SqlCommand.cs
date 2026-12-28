namespace TuttiBot.TestHost;

/// <summary>A statement that brings the journey's own temporary database into a state that is slow to reach by hand.</summary>
public sealed record SqlCommand(string Sql);
