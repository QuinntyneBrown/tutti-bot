-- The order in which job ends were handled, which the job-ended check follows, and what Tutti says of a job
-- that did not succeed.
ALTER TABLE engine_requests ADD COLUMN handled_number INTEGER;
ALTER TABLE engine_requests ADD COLUMN problem TEXT;
