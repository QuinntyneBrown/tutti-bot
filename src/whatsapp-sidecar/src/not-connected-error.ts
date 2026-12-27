export class NotConnectedError extends Error {
  constructor() {
    super('WhatsApp is not connected.');
  }
}
