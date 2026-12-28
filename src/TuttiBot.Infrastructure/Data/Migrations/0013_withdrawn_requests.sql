-- A request whose prompt holds something the owner deleted. Its answer is not used and its job is cancelled.
ALTER TABLE engine_requests ADD COLUMN withdrawn INTEGER NOT NULL DEFAULT 0;
