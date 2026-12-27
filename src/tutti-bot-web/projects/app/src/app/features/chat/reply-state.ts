export interface ReplyState {
  readonly pending: boolean;
  /** Why the reply waits, when it does. */
  readonly detail: string | null;
}
