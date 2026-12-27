/** The parts of the host's state a `changed` event names. */
export const AREAS = ['messages', 'bots', 'work', 'health'] as const;

export type Area = (typeof AREAS)[number];
