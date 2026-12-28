import { type MeetingParticipant } from './meeting-participant';

export interface MeetingSummary {
  id: string;
  title: string;
  state: 'Open' | 'Processing' | 'Done';
  startedAt: string;
  endedAt: string | null;
  untrusted: boolean;
  minutesError: string | null;
  hasMinutes: boolean;
  participants: MeetingParticipant[];
}
