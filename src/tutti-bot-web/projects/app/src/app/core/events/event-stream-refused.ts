export class EventStreamRefused extends Error {
  constructor(readonly status: number) {
    super(`The host refused the event stream: ${status}.`);
  }
}
