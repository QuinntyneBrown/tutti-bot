-- The schema of docs/detailed-designs/platform/data-store. Times are UTC ISO 8601 text and IDs are UUID text.
-- Add a later change as a new numbered file; never edit this one once it has run anywhere.

CREATE TABLE bots (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    name_key TEXT NOT NULL UNIQUE,
    purpose TEXT NOT NULL,
    agents_file TEXT NOT NULL DEFAULT '',
    status TEXT NOT NULL,
    steps_per_wake_up INTEGER NOT NULL,
    daily_calls INTEGER NOT NULL,
    heartbeat_minutes INTEGER NOT NULL
);

CREATE TABLE goals (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    title TEXT NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    status TEXT NOT NULL,
    follow_up_on TEXT,
    untrusted INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE goal_notes (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    goal_id TEXT NOT NULL REFERENCES goals(id) ON DELETE CASCADE,
    at TEXT NOT NULL,
    text TEXT NOT NULL
);

CREATE TABLE research_times (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    local_time TEXT NOT NULL,
    PRIMARY KEY (bot_id, local_time)
);

CREATE TABLE research_runs (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    local_date TEXT NOT NULL,
    local_time TEXT NOT NULL,
    PRIMARY KEY (bot_id, local_date, local_time)
);

CREATE TABLE watched_folders (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    path TEXT NOT NULL,
    PRIMARY KEY (bot_id, path)
);

CREATE TABLE seen_files (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    path TEXT NOT NULL,
    size INTEGER NOT NULL,
    modified_at TEXT NOT NULL,
    PRIMARY KEY (bot_id, path)
);

CREATE TABLE check_markers (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    check_name TEXT NOT NULL,
    marker TEXT NOT NULL,
    PRIMARY KEY (bot_id, check_name)
);

CREATE TABLE conversations (
    id TEXT PRIMARY KEY,
    bot_id TEXT REFERENCES bots(id),
    meeting_id TEXT REFERENCES meetings(id),
    quiet_since TEXT NOT NULL
);
CREATE UNIQUE INDEX conversations_one_per_bot ON conversations(bot_id) WHERE meeting_id IS NULL;

CREATE TABLE messages (
    id TEXT PRIMARY KEY,
    conversation_id TEXT NOT NULL REFERENCES conversations(id) ON DELETE CASCADE,
    bot_id TEXT REFERENCES bots(id),
    meeting_id TEXT REFERENCES meetings(id),
    sender TEXT NOT NULL,
    channel TEXT NOT NULL,
    text TEXT NOT NULL,
    at TEXT NOT NULL,
    untrusted INTEGER NOT NULL DEFAULT 0,
    too_long INTEGER NOT NULL DEFAULT 0,
    external_id TEXT UNIQUE,
    action_id TEXT UNIQUE
);
CREATE INDEX messages_by_bot ON messages(bot_id);

CREATE TABLE wake_ups (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    origin TEXT NOT NULL,
    state TEXT NOT NULL,
    held_reason TEXT,
    held_on TEXT,
    dedupe_key TEXT NOT NULL UNIQUE,
    message_id TEXT,
    step_count INTEGER NOT NULL DEFAULT 0,
    more INTEGER NOT NULL DEFAULT 1,
    tainted INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL
);
CREATE INDEX wake_ups_by_state ON wake_ups(state);

CREATE TABLE wake_steps (
    wake_up_id TEXT NOT NULL REFERENCES wake_ups(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    number INTEGER NOT NULL,
    request_id TEXT NOT NULL,
    PRIMARY KEY (wake_up_id, number)
);

CREATE TABLE extraction_batches (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    conversation_id TEXT NOT NULL,
    first_message_id TEXT NOT NULL,
    last_message_id TEXT NOT NULL,
    state TEXT NOT NULL,
    attempts INTEGER NOT NULL DEFAULT 0,
    next_try_at TEXT
);

CREATE TABLE research_results (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    request TEXT NOT NULL,
    summary TEXT NOT NULL,
    findings TEXT NOT NULL,
    at TEXT NOT NULL
);

CREATE TABLE memories (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    type TEXT NOT NULL,
    text TEXT NOT NULL,
    vector BLOB,
    model TEXT,
    owner_corrected INTEGER NOT NULL DEFAULT 0,
    untrusted INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);
CREATE INDEX memories_by_bot ON memories(bot_id);

CREATE TABLE memory_sources (
    memory_id TEXT NOT NULL REFERENCES memories(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    message_id TEXT NOT NULL,
    PRIMARY KEY (memory_id, message_id)
);

CREATE TABLE suppressed_messages (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    message_id TEXT NOT NULL,
    PRIMARY KEY (bot_id, message_id)
);

CREATE TABLE actions (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    wake_up_id TEXT NOT NULL,
    step INTEGER NOT NULL,
    ordinal INTEGER NOT NULL,
    kind TEXT NOT NULL,
    "values" TEXT NOT NULL,
    reason TEXT NOT NULL,
    state TEXT NOT NULL,
    policy_result TEXT,
    tainted INTEGER NOT NULL DEFAULT 0,
    UNIQUE (wake_up_id, step, ordinal)
);

CREATE TABLE approvals (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    action_id TEXT NOT NULL REFERENCES actions(id) ON DELETE CASCADE,
    digest TEXT NOT NULL,
    content TEXT NOT NULL,
    code TEXT,
    state TEXT NOT NULL,
    expires_at TEXT NOT NULL
);

CREATE TABLE outside_attempts (
    action_id TEXT PRIMARY KEY REFERENCES actions(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    started_at TEXT NOT NULL,
    finished_at TEXT,
    outcome TEXT
);

CREATE TABLE policy_defaults (
    kind TEXT PRIMARY KEY,
    decision TEXT NOT NULL
);

CREATE TABLE policy_overrides (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    kind TEXT NOT NULL,
    decision TEXT NOT NULL,
    PRIMARY KEY (bot_id, kind)
);

CREATE TABLE call_counts (
    bot_id TEXT NOT NULL REFERENCES bots(id),
    local_date TEXT NOT NULL,
    used INTEGER NOT NULL,
    PRIMARY KEY (bot_id, local_date)
);

CREATE TABLE watch_items (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    description TEXT NOT NULL,
    url TEXT,
    interval TEXT NOT NULL,
    next_check_at TEXT NOT NULL,
    target_amount TEXT,
    target_currency TEXT,
    untrusted INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE price_readings (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    watch_item_id TEXT NOT NULL REFERENCES watch_items(id) ON DELETE CASCADE,
    amount TEXT NOT NULL,
    currency TEXT NOT NULL,
    read_at TEXT NOT NULL,
    source TEXT NOT NULL
);

CREATE TABLE engine_requests (
    id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    purpose TEXT NOT NULL,
    body TEXT NOT NULL,
    key TEXT NOT NULL,
    state TEXT NOT NULL,
    job_id TEXT,
    first_sent_at TEXT,
    next_try_at TEXT,
    send_failures INTEGER NOT NULL DEFAULT 0,
    job_status TEXT NOT NULL,
    job_attempt INTEGER NOT NULL DEFAULT 0,
    waiting_message TEXT,
    last_event_id TEXT,
    last_output_at TEXT,
    stall_reported_at TEXT,
    result TEXT,
    handled_at TEXT,
    retry_of TEXT,
    conversation_id TEXT,
    batch_id TEXT,
    memory_ids TEXT,
    action_id TEXT,
    wake_up_id TEXT,
    step INTEGER,
    attempt INTEGER NOT NULL DEFAULT 1,
    rebuild INTEGER NOT NULL DEFAULT 0,
    UNIQUE (action_id, attempt),
    UNIQUE (wake_up_id, step, attempt, rebuild)
);
CREATE INDEX engine_requests_by_state ON engine_requests(state);

CREATE TABLE reply_timings (
    message_id TEXT PRIMARY KEY,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    queued_ms INTEGER NOT NULL,
    run_ms INTEGER NOT NULL,
    host_ms INTEGER NOT NULL,
    total_ms INTEGER NOT NULL
);

CREATE TABLE contacts (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    notes TEXT NOT NULL DEFAULT '',
    follow_up_on TEXT,
    written_by TEXT NOT NULL,
    source TEXT NOT NULL,
    written_at TEXT NOT NULL,
    untrusted INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE entities (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    kind TEXT NOT NULL,
    follow_up_on TEXT,
    written_by TEXT NOT NULL,
    source TEXT NOT NULL,
    written_at TEXT NOT NULL,
    untrusted INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE life_events (
    id TEXT PRIMARY KEY,
    date TEXT NOT NULL,
    title TEXT NOT NULL,
    follow_up_on TEXT,
    written_by TEXT NOT NULL,
    source TEXT NOT NULL,
    written_at TEXT NOT NULL,
    untrusted INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE life_event_contacts (
    life_event_id TEXT NOT NULL REFERENCES life_events(id) ON DELETE CASCADE,
    contact_id TEXT NOT NULL REFERENCES contacts(id) ON DELETE CASCADE,
    PRIMARY KEY (life_event_id, contact_id)
);

CREATE TABLE follow_up_bots (
    record_id TEXT NOT NULL,
    bot_id TEXT NOT NULL REFERENCES bots(id),
    PRIMARY KEY (record_id, bot_id)
);

CREATE TABLE meetings (
    id TEXT PRIMARY KEY,
    title TEXT NOT NULL,
    state TEXT NOT NULL,
    started_at TEXT NOT NULL
);

CREATE TABLE meeting_participants (
    meeting_id TEXT NOT NULL REFERENCES meetings(id) ON DELETE CASCADE,
    bot_id TEXT NOT NULL,
    position INTEGER NOT NULL,
    PRIMARY KEY (meeting_id, bot_id)
);

CREATE TABLE meeting_parts (
    meeting_id TEXT NOT NULL REFERENCES meetings(id) ON DELETE CASCADE,
    number INTEGER NOT NULL,
    state TEXT NOT NULL,
    text TEXT,
    PRIMARY KEY (meeting_id, number)
);

CREATE TABLE minutes (
    meeting_id TEXT PRIMARY KEY REFERENCES meetings(id) ON DELETE CASCADE,
    text TEXT NOT NULL,
    date TEXT NOT NULL,
    untrusted INTEGER NOT NULL DEFAULT 0
);

-- Kept when a bot is deleted, with its content and reason redacted, so it references no bot row.
CREATE TABLE action_log (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    bot_id TEXT NOT NULL,
    at TEXT NOT NULL,
    action_id TEXT,
    kind TEXT NOT NULL,
    content TEXT,
    reason TEXT,
    policy_result TEXT,
    outcome TEXT NOT NULL
);

CREATE TABLE notices (
    id TEXT PRIMARY KEY,
    kind TEXT NOT NULL,
    dedupe_key TEXT NOT NULL UNIQUE,
    text TEXT NOT NULL,
    at TEXT NOT NULL
);

CREATE TABLE deliveries (
    id TEXT PRIMARY KEY,
    message_id TEXT,
    notice_id TEXT,
    channel TEXT NOT NULL,
    state TEXT NOT NULL,
    dedupe_key TEXT NOT NULL UNIQUE,
    sent_at TEXT
);

CREATE TABLE callback_deliveries (
    delivery_id TEXT PRIMARY KEY,
    received_at TEXT NOT NULL
);

CREATE TABLE sessions (
    id_hash TEXT PRIMARY KEY,
    token_hash TEXT NOT NULL,
    last_used_at TEXT NOT NULL
);

CREATE TABLE sent_message_ids (
    id TEXT PRIMARY KEY,
    sent_at TEXT NOT NULL
);

CREATE TABLE settings (
    key TEXT PRIMARY KEY,
    value TEXT NOT NULL
);

CREATE TABLE health_checks (
    dependency TEXT PRIMARY KEY,
    state TEXT NOT NULL,
    detail TEXT,
    checked_at TEXT NOT NULL
);
