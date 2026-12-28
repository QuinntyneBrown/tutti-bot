/** The kept connection to Tutti; the host never tells the token. */
export interface EngineSettings {
  readonly address: string | null;
  readonly clientName: string | null;
  /** Where the token is kept, such as "the Keychain". */
  readonly tokenStore: string;
}
