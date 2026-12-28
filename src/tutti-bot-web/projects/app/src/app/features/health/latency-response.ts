import { type LatencyMetric } from './latency-metric';

export interface LatencyResponse {
  replies: number;
  measured: boolean;
  medianTargetMs: number;
  p95TargetMs: number;
  total: LatencyMetric;
}
