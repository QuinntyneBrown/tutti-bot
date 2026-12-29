export interface HealthResponse {
  database: { schema: number; checkedAt: string };
  engine: { state: string; checkedAt: string | null };
  whatsapp: { state: string; checkedAt: string };
  embedding: { available: boolean; problem: string | null; pendingCount: number; checkedAt: string };
  profiles: {
    thinkProfile: string;
    researchProfile: string;
    containmentPassed: boolean;
    checkedCli: string | null;
    checkedAt: string | null;
  };
  limits: {
    botCount: number;
    callsUsedToday: number;
    dailyCallCap: number;
    checkedAt: string;
  };
}
