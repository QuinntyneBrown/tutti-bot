export interface Delivery {
  readonly channel: 'WhatsApp' | 'Email';
  /** Unclear: it may have arrived. */
  readonly state: 'Pending' | 'Sending' | 'Sent' | 'Failed' | 'Unclear';
}
