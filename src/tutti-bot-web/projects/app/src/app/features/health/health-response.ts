export interface HealthResponse {
  database: { schema: number };
  engine: { state: string; checkedAt: string | null };
  whatsapp: { state: string };
  embedding: { available: boolean; problem: string | null; pendingCount: number };
}
