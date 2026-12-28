-- The owner was told that day that the bot has no call left (L2-012).
ALTER TABLE call_counts ADD COLUMN limit_told INTEGER NOT NULL DEFAULT 0;
