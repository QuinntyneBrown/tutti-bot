-- A time is due only after it was set. The marker of the research time check says which one ran last.
ALTER TABLE research_times ADD COLUMN added_at TEXT NOT NULL DEFAULT '0001-01-01T00:00:00.0000000+00:00';
DROP TABLE research_runs;
