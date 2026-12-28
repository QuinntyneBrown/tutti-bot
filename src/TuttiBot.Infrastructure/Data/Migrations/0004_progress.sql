-- What a progress answer listed, as JSON, and the times it needs.
ALTER TABLE messages ADD COLUMN progress TEXT;
ALTER TABLE actions ADD COLUMN ended_at TEXT;
ALTER TABLE engine_requests ADD COLUMN started_at TEXT;
