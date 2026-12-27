namespace TuttiBot.Infrastructure.Data;

public sealed class NewerSchemaException(int found, int latest)
    : Exception($"The database has schema {found} and this version knows {latest}. Start the newer Tutti Bot.");
