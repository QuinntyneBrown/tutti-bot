import { type ProfileInstruction } from './profile-instruction';

export interface Settings {
  readonly engine: {
    readonly address: string | null;
    readonly clientName: string | null;
    readonly state:
      | 'Unknown'
      | 'Connected'
      | 'Unreachable'
      | 'TokenRejected'
      | 'NotConfigured'
      | 'CertificateNotTrusted';
    readonly tokenStore: string;
  };
  readonly dataAcknowledgedAt: string | null;
  readonly instructions: readonly ProfileInstruction[];
}
