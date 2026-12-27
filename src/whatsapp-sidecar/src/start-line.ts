/** The one line the host writes to the sidecar's standard input. No secret is passed any other way. */
export interface StartLine {
  protocol: 1;
  secret: string;
  /** 32 bytes, base64. */
  stateKey: string;
  hostUrl: string;
  stateDir: string;
}
