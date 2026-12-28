import { type FeedbackTone } from '@tutti/components';

/** What became of the owner's last answer, said above the request it is about. */
export interface ApprovalNotice {
  readonly approvalId: string;
  readonly tone: FeedbackTone;
  readonly lead: string;
  readonly text: string;
}
