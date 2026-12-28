/** What the log is narrowed to. An empty text lets all through. */
export interface ActionFilter {
  readonly bot: string;
  readonly kind: string;
  readonly outcome: string;
}
