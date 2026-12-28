-- Tutti's code for why a job waits, beside its words for it.
ALTER TABLE engine_requests ADD COLUMN waiting_reason TEXT;
