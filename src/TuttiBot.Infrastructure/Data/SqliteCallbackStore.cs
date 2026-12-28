using TuttiBot.Application.Engine;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteCallbackStore(Database database) : ICallbackStore
{
    // Tutti makes its last try within 8 minutes.
    private static readonly TimeSpan Kept = TimeSpan.FromDays(7);

    public bool Handled(Guid deliveryId) => database.Query(
        "SELECT 1 FROM callback_deliveries WHERE delivery_id = $id", row => row.GetInt32(0), ("$id", deliveryId)).Count > 0;

    public void Add(Guid deliveryId, DateTimeOffset at) => database.InTransaction(connection =>
    {
        connection.Execute("DELETE FROM callback_deliveries WHERE received_at < $old", ("$old", at - Kept));
        connection.Execute(
            "INSERT INTO callback_deliveries (delivery_id, received_at) VALUES ($id, $at) ON CONFLICT DO NOTHING",
            ("$id", deliveryId), ("$at", at));
    });
}
