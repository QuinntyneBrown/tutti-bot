import { type Approval } from '../features/approvals/approval';

export interface ApprovalCount {
  readonly waiting: number;
  readonly newest: Approval | null;
}
