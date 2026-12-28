import { type ActionEntry } from './action-entry';
import { entryFacts } from './entry-facts';

const ENTRY: ActionEntry = {
  row: {
    id: 1,
    bot: 'Scout',
    kind: 'email.send',
    title: 'Send an email',
    policy: 'Ask',
    outcome: 'Done',
    endedAt: '2026-12-27T14:06:48',
  },
  reason: 'It ends soon',
  values: { subject: 'Renewal' },
  decision: 'Approved',
  channel: 'WhatsApp',
  decidedAt: '2026-12-27T14:06:40',
  proposedAt: '2026-12-27T14:06:02',
};

const read = (change: Partial<ActionEntry>) =>
  Object.fromEntries(entryFacts({ ...ENTRY, ...change }).map(({ term, text }) => [term, text]));

describe('entryFacts', () => {
  it('says what was decided, where and when', () => {
    expect(read({})).toEqual({
      Bot: 'Scout',
      Reason: 'It ends soon',
      Content: 'Subject: Renewal',
      Policy: 'Ask',
      'Your decision': 'Approved in WhatsApp, 14:06',
      Proposed: '27 Dec 2026 14:06:02',
      Ended: '27 Dec 2026 14:06:48',
    });
    expect(read({ decision: null })['Your decision']).toBe('Not offered');
    expect(read({ decision: 'Expired', channel: null })['Your decision']).toBe('No answer in time');
  });

  it('says when an outside action may or may not have been done', () => {
    expect(read({ detail: 'Unclear' })['How it ended']).toBe('It isn’t known whether it was done.');
    expect(read({ detail: 'Done' })['How it ended']).toBeUndefined();
  });

  it('says what an older entry never recorded', () => {
    const facts = read({ proposedAt: null, row: { ...ENTRY.row, policy: null } });
    expect([facts['Policy'], facts['Proposed']]).toEqual(['Not recorded', 'Not recorded']);
  });
});
