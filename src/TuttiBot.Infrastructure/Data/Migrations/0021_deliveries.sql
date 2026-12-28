-- A request to approve is delivered like a message (L2-045).
ALTER TABLE deliveries ADD COLUMN approval_id TEXT;
CREATE INDEX deliveries_by_state ON deliveries(state);
CREATE INDEX deliveries_by_message ON deliveries(message_id);

-- A request that was answered needs no notice any more.
CREATE TRIGGER drop_answered_notice AFTER UPDATE OF state ON approvals WHEN new.state <> 'Pending'
BEGIN
    DELETE FROM deliveries WHERE approval_id = new.id AND state = 'Pending';
END;
