-- The times Tutti reports for each ended job, and replies whose job reported no start.
ALTER TABLE engine_requests ADD COLUMN queued_ms INTEGER;
ALTER TABLE engine_requests ADD COLUMN run_ms INTEGER;
ALTER TABLE engine_requests ADD COLUMN job_ms INTEGER;

DROP TABLE reply_timings;
CREATE TABLE reply_timings (
    message_id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    queued_ms INTEGER,
    run_ms INTEGER,
    host_ms INTEGER NOT NULL,
    total_ms INTEGER NOT NULL
);
