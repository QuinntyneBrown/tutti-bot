-- When the host learned of the job's status, from which a stall counts (L2-005).
ALTER TABLE engine_requests ADD COLUMN status_at TEXT;
UPDATE engine_requests SET status_at = coalesce(started_at, first_sent_at) WHERE state = 'Accepted';
