-- An action has at most one request that waits and one that was approved.
CREATE UNIQUE INDEX approvals_pending ON approvals(action_id) WHERE state = 'Pending';
CREATE UNIQUE INDEX approvals_approved ON approvals(action_id) WHERE state = 'Approved';
