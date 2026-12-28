-- The IDs of what came from WhatsApp, so that a message sent to the host again is handled once (L2-047). Of a message
-- that was dropped nothing else is kept.
CREATE TABLE received_message_ids (
    id TEXT PRIMARY KEY,
    received_at TEXT NOT NULL
);
CREATE INDEX received_message_ids_by_time ON received_message_ids (received_at);
