// The agent behind the Tutti double: it runs no CLI and calls no model. A test scripts its next answers;
// without a script it gives the same answer for the same draft.

const MESSAGE = /^## The owner's message\r?\n([^\n]*)/m;

/** Answers that find nothing, for what a host asks beside its bots' next steps, by the field each must have. */
const NOTHING = { items: { items: [] }, decisions: { decisions: [] }, findings: { summary: 'Nothing found', findings: [] } };

export function scriptedAgent() {
  const queue = [];
  return {
    script(answers) {
      queue.push(...answers);
    },
    /** `{ output }` or `{ status: 'Failed', summary }` for one job. */
    answer(draft) {
      if (queue.length) return queue.shift();
      const required = draft.output?.schema?.required ?? [];
      const nothing = Object.keys(NOTHING).find((field) => required.includes(field));
      if (nothing) return { output: NOTHING[nothing] };
      if (required.includes('actions')) {
        const said = MESSAGE.exec(draft.prompt)?.[1]?.trim() ?? 'nothing';
        return {
          output: {
            actions: [{ kind: 'message.owner', values: { text: `Scripted reply to: ${said}` }, reason: 'The owner wrote.' }],
            more: false,
          },
        };
      }
      return { output: { action: 'notify_owner', reason: 'Below the target price' } };
    },
  };
}
