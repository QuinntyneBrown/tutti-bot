CREATE TABLE diagnostic_logs (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    at TEXT NOT NULL,
    level TEXT NOT NULL,
    message TEXT NOT NULL,
    bot_id TEXT,
    wake_up_id TEXT,
    action_id TEXT,
    job_id TEXT
);

CREATE INDEX diagnostic_logs_at ON diagnostic_logs(at);
