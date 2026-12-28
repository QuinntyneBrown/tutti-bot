export interface HealthResponse {
  database: { schema: number };
  engine: { state: string; checkedAt: string | null };
  whatsapp: { state: string };
}
