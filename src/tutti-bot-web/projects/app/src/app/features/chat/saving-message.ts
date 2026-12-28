/** A message on its way to the host, shown before it is saved. */
export interface SavingMessage {
  readonly text: string;
  readonly at: Date;
}
