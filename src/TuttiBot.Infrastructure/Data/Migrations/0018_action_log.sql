ALTER TABLE actions ADD COLUMN proposed_at TEXT;
ALTER TABLE approvals ADD COLUMN answered_at TEXT;
ALTER TABLE approvals ADD COLUMN channel TEXT;

ALTER TABLE action_log ADD COLUMN decision TEXT;
ALTER TABLE action_log ADD COLUMN channel TEXT;
ALTER TABLE action_log ADD COLUMN decided_at TEXT;
ALTER TABLE action_log ADD COLUMN proposed_at TEXT;
-- Why it was rejected, or how an outside action ended.
ALTER TABLE action_log ADD COLUMN detail TEXT;
UPDATE action_log SET detail = policy_result, policy_result = NULL;
CREATE UNIQUE INDEX action_log_once ON action_log(action_id) WHERE action_id IS NOT NULL;
CREATE INDEX action_log_by_time ON action_log(at);

-- What the log says of an action. The request closes before its action does, so its answer is there.
CREATE VIEW ended_actions AS
SELECT a.id, a.bot_id, a.kind, a."values" AS content, a.reason, a.policy_result, a.state, a.proposed_at,
    coalesce(a.ended_at, p.answered_at, p.expires_at) AS ended_at, p.state AS decision, p.channel, p.answered_at, o.outcome AS detail
FROM actions a
LEFT JOIN approvals p ON p.id = (
    SELECT id FROM approvals WHERE action_id = a.id AND state IN ('Approved', 'Declined', 'Expired') ORDER BY rowid DESC LIMIT 1)
LEFT JOIN outside_attempts o ON o.action_id = a.id
WHERE a.state IN ('Done', 'Failed', 'Declined', 'Expired');

INSERT INTO action_log (bot_id, at, action_id, kind, content, reason, policy_result, outcome, decision, channel, decided_at, proposed_at, detail)
SELECT bot_id, coalesce(ended_at, strftime('%Y-%m-%dT%H:%M:%f0000+00:00', 'now')), id, kind, content, reason, policy_result, state, decision,
    channel, answered_at, proposed_at, detail
FROM ended_actions ORDER BY ended_at;

-- In the transaction that ends the action, whichever code ends it, and only once (L2-040).
CREATE TRIGGER log_ended_action AFTER UPDATE OF state ON actions
WHEN NEW.state IN ('Done', 'Failed', 'Declined', 'Expired') AND NOT EXISTS (SELECT 1 FROM action_log WHERE action_id = NEW.id)
BEGIN
    INSERT INTO action_log (bot_id, at, action_id, kind, content, reason, policy_result, outcome, decision, channel, decided_at, proposed_at, detail)
    SELECT bot_id, coalesce(ended_at, strftime('%Y-%m-%dT%H:%M:%f0000+00:00', 'now')), id, kind, content, reason, policy_result, state, decision,
        channel, answered_at, proposed_at, detail
    FROM ended_actions WHERE id = NEW.id;
END;
