-- What is in the chat already was never read for memories, so it still will be.
ALTER TABLE messages ADD COLUMN extracted INTEGER NOT NULL DEFAULT 0;
CREATE INDEX messages_to_extract ON messages(bot_id) WHERE extracted = 0;
