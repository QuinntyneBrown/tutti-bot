/** The newest reply of any bot. */
export interface LatestReply {
  readonly id: string;
  readonly botId: string;
  readonly bot: string;
  readonly text: string;
  /** The ended job it reports, if it does. */
  readonly job: {
    readonly title: string;
    readonly status: 'Succeeded' | 'Failed' | 'Cancelled';
  } | null;
}
