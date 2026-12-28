export type ProgressState = 'Running' | 'Queued' | 'Waiting' | 'Done' | 'Failed';

/** What the host's answer to “How’s it going?” listed when it was asked. */
export interface Progress {
  readonly items: readonly {
    readonly title: string;
    readonly state: ProgressState;
    readonly detail: string;
  }[];
  readonly tuttiStopped: boolean;
  /** When Tutti last answered, if it was stopped. */
  readonly readAt: string | null;
}
