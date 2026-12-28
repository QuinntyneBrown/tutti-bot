-- What a message tells that was not asked for, and until when a condition of the whole host held (L2-045).
ALTER TABLE messages ADD COLUMN notice TEXT;
ALTER TABLE notices ADD COLUMN ended_at TEXT;
