-- What an extraction found and a comparison has not decided on yet. A row goes when its batch ends.
CREATE TABLE compared_items (
    batch_id TEXT NOT NULL REFERENCES extraction_batches(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    ordinal INTEGER NOT NULL,
    type TEXT NOT NULL,
    text TEXT NOT NULL,
    sources TEXT NOT NULL,
    offered TEXT NOT NULL DEFAULT '[]',
    PRIMARY KEY (batch_id, ordinal)
);

-- What a memory said before it was replaced. It goes with the memory.
CREATE TABLE memory_versions (
    memory_id TEXT NOT NULL REFERENCES memories(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    text TEXT NOT NULL,
    until TEXT NOT NULL
);
CREATE INDEX memory_versions_by_memory ON memory_versions(memory_id);
