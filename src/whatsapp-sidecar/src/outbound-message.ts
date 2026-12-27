export interface OutboundMessage {
  deliveryId: string;
  /** Chosen by the host, so that it knows an echo of its own reply. */
  messageId: string;
  to: string;
  text: string;
}
