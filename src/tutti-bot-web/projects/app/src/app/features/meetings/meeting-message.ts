export interface MeetingMessage {
  id: string;
  botId: string | null;
  sender: string;
  text: string;
  at: string;
  untrusted: boolean;
}
