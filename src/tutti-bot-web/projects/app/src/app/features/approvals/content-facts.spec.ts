import { type Approval } from './approval';
import { contentFacts } from './content-facts';

describe('contentFacts', () => {
  // Traces to: L2-036
  it('shows what would change beside every new value', () => {
    const approval: Partial<Approval> = {
      values: { goalId: 'g1', status: 'Done', followUpOn: null },
      current: { title: 'Renew', description: '', status: 'Active', followUpOn: '2026-12-15' },
      files: [],
    };

    expect(contentFacts(approval as Approval)).toEqual([
      { term: 'Now', text: 'Title: Renew\nStatus: Active\nFollow up on: 2026-12-15' },
      { term: 'Goal id', text: 'g1' },
      { term: 'Status', text: 'Done' },
      { term: 'Follow up on', text: 'None' },
    ]);
  });

  // Traces to: L2-024
  it('shows the record that a deletion takes', () => {
    const approval: Partial<Approval> = {
      kind: 'records.delete',
      values: { type: 'event', id: 'e1' },
      current: {
        record: 'Life event: Nana’s 70th birthday',
        date: '2027-01-09',
        note: '',
        everyYear: null,
        followUp: '2027-01-02',
        writtenBy: 'You',
        writtenAt: '2020-12-12T19:04:00Z',
        source: 'This app',
      },
      files: [],
    };

    expect(contentFacts(approval as Approval)).toEqual([
      { term: 'Record', text: 'Life event: Nana’s 70th birthday' },
      { term: 'Date', text: '9 January 2027' },
      { term: 'Follow up', text: '2 January 2027' },
      { term: 'Written by', text: expect.stringMatching(/^You, 1[23] December \d\d:04$/) },
      { term: 'Source', text: 'This app' },
    ]);
  });

  // Traces to: L2-052
  it('shows the whole question of research, what goes with it and where it goes', () => {
    const question = 'What does it cost? '.repeat(100);
    const approval: Partial<Approval> = {
      kind: 'research.run',
      values: { question },
      current: { watchedItems: ['Camera · 90 EUR', 'Lens'] },
      files: [],
    };

    expect(contentFacts(approval as Approval)).toEqual([
      { term: 'Now', text: 'Watched items: Camera · 90 EUR\nLens' },
      { term: 'Question', text: question },
      {
        term: 'Sent to',
        text: 'A restricted research job. No memories, contacts or chats are included.',
      },
    ]);
  });
});
