// Synthetic issues written exactly as docs/issues/TEMPLATE.md lays them out.
const issue = ({ number, title, status = 'Open', type = 'Slice', journey = 'Ask for work', effort = 1, links = [], checks = [] }) =>
  [
    `# ${number} ${title}`,
    '',
    `**Status:** ${status}`,
    `**Type:** ${type}`,
    `**Journey:** ${journey}`,
    `**Effort:** ${effort}`,
    '',
    ...links,
    '',
    '## Acceptance criteria',
    '',
    ...checks,
    '',
  ].join('\n');

export const epicLink = '- Parent epic [001 — Synthetic epic](001-synthetic-epic.md).';

export const fixtures = {
  'docs/issues/001-synthetic-epic.md': issue({ number: '001', title: 'Synthetic epic', type: 'Epic', effort: 5 }),
  'docs/issues/002-first-slice.md': issue({
    number: '002',
    title: 'First slice',
    status: 'Completed',
    effort: 2,
    links: [epicLink],
    checks: ['- [x] Send a message', '- [x] See the reply'],
  }),
  'docs/issues/003-second-slice.md': issue({
    number: '003',
    title: 'Second slice',
    journey: 'Check progress',
    effort: 3,
    links: [epicLink, '- Depends on [002](002-first-slice.md), [004](004-broken-reply.md).'],
    checks: ['- [x] Ask how it is going', '- [ ] Read the answer'],
  }),
  'docs/issues/004-broken-reply.md': issue({ number: '004', title: 'Broken reply', type: 'Bug', effort: 0.5 }),
};
