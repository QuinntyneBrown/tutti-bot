/** The newest reply of any bot, or notice of the host. */
export interface LatestReply {
  readonly id: string;
  readonly botId: string;
  readonly bot: string;
  readonly text: string;
  /** What a notice of the host is about; null for a bot's own words. */
  readonly notice: 'Plain' | 'DailyLimit' | 'StalledJob' | 'UnclearOutcome' | null;
  /** The ended job it reports, if it does. */
  readonly job: {
    readonly title: string;
    readonly status: 'Succeeded' | 'Failed' | 'Cancelled';
  } | null;
}
