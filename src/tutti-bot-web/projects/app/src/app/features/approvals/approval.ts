import { type ApprovalFile } from './approval-file';

/** A request as the host shows it. `digest` stands for exactly this content. */
export interface Approval {
  readonly id: string;
  readonly actionId: string;
  readonly botId: string;
  readonly bot: string;
  readonly kind: string;
  /** The kind in plain words, then what it is about. */
  readonly title: string;
  readonly reason: string;
  readonly values: Readonly<Record<string, unknown>>;
  /** What the action would change, as it is now. */
  readonly current: Readonly<Record<string, unknown>> | null;
  readonly files: readonly ApprovalFile[];
  readonly digest: string;
  readonly state: 'Pending' | 'Approved' | 'Declined' | 'Expired' | 'Superseded';
  readonly expiresAt: string;
  /** The action was proposed after reading outside text. */
  readonly untrusted: boolean;
  /** When the approved action ended without anyone knowing whether it happened. */
  readonly unclearAt: string | null;
}
