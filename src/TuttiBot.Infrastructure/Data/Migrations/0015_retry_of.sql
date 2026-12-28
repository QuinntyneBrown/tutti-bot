-- The action whose unclear outcome made the owner ask again (L2-038). Each is asked for again once.
ALTER TABLE actions ADD COLUMN retry_of TEXT REFERENCES actions(id) ON DELETE SET NULL;
CREATE UNIQUE INDEX actions_retry_of ON actions(retry_of) WHERE retry_of IS NOT NULL;
