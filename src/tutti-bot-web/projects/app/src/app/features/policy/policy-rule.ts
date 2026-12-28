import { type PolicyDecision } from './policy-decision';

/** Whether actions of one kind run or ask. */
export interface PolicyRule {
  readonly kind: string;
  readonly title: string;
  /** It reaches somebody else and cannot be taken back. */
  readonly outside: boolean;
  /** What applies to every bot. */
  readonly default: PolicyDecision;
  /** What applies to the chosen bot instead. */
  readonly own?: PolicyDecision | null;
}
