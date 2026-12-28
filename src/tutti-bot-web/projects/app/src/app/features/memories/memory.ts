/** Something a bot keeps from its conversations. */
export interface Memory {
  readonly id: string;
  readonly type: 'Fact' | 'Preference' | 'Decision';
  readonly text: string;
  readonly origin: 'Message' | 'WhatsApp' | 'Chat' | 'Meeting' | 'Unknown';
  /** When the last message it came from was sent. */
  readonly saidAt?: string | null;
  /** The owner wrote its text. */
  readonly corrected: boolean;
  readonly createdAt: string;
  readonly updatedAt: string;
}
