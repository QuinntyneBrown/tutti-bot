export interface DiagnosticLogRow {
  id: number;
  at: string;
  level: string;
  message: string;
  botId: string | null;
  wakeUpId: string | null;
  actionId: string | null;
  jobId: string | null;
}
