export interface MeetingParticipant {
  botId: string;
  name: string;
  position: number;
  skipReason: string | null;
}
