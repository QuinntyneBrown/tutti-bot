/** The limits as typed; null is an empty field. */
export interface LimitsFields {
  readonly stepsPerWakeUp: number | null;
  readonly dailyCalls: number | null;
  readonly heartbeatMinutes: number | null;
  readonly runningStallMinutes: number | null;
  readonly queuedStallMinutes: number | null;
}
