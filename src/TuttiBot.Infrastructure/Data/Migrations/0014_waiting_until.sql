-- When Tutti expects a limit of the agent to be reset (L2-059).
ALTER TABLE engine_requests ADD COLUMN waiting_until TEXT;
