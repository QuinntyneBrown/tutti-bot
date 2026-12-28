ALTER TABLE meetings ADD COLUMN ended_at TEXT;
ALTER TABLE meetings ADD COLUMN untrusted INTEGER NOT NULL DEFAULT 0;
ALTER TABLE meetings ADD COLUMN minutes_error TEXT;
ALTER TABLE meeting_participants ADD COLUMN skip_reason TEXT;

CREATE TABLE meeting_participant_parts (
    meeting_id TEXT NOT NULL REFERENCES meetings(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL,
    part_number INTEGER NOT NULL,
    state TEXT NOT NULL,
    PRIMARY KEY (meeting_id, bot_id, part_number)
);
