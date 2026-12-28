import { type MeetingMessage } from './meeting-message';
import { type MeetingParticipant } from './meeting-participant';
import { type Minutes } from './minutes';

export interface MeetingDetail {
  id: string;
  title: string;
  state: 'Open' | 'Processing' | 'Done';
  startedAt: string;
  endedAt: string | null;
  untrusted: boolean;
  minutesError: string | null;
  participants: MeetingParticipant[];
  messages: MeetingMessage[];
  minutes: Minutes | null;
}
