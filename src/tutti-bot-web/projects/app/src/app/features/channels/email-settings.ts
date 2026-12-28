export interface EmailSettings {
  server: string | null;
  port: number | null;
  user: string | null;
  ownerAddress: string | null;
  passwordStored: boolean;
  passwordStore: string;
  notices: string;
}
