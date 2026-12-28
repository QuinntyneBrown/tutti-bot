import { type Locator, type Page } from '@playwright/test';

export class ChatPage {
  readonly heading: Locator;
  readonly composer: Locator;
  readonly sendButton: Locator;
  readonly replyStatus: Locator;
  /** The status under a message that is not saved yet. */
  readonly saving: Locator;
  /** Why a reply waits or will not come. */
  readonly reason: Locator;
  readonly changeLimit: Locator;
  /** Leads from the reason to setup. */
  readonly finishSetup: Locator;
  readonly seeJob: Locator;
  readonly emptyState: Locator;
  readonly earlierButton: Locator;
  readonly earlierFailed: Locator;
  readonly tryAgain: Locator;
  readonly messages: Locator;
  /** “Scout is thinking…” */
  readonly pending: Locator;
  /** The list that announces new messages. */
  readonly live: Locator;
  readonly progressButton: Locator;
  /** The list of each answer to a progress question, and what is said about where it comes from. */
  readonly progress: Locator;
  readonly source: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.composer = page.getByRole('textbox', { name: /^Message to / });
    this.sendButton = page.getByRole('button', { name: 'Send' });
    this.messages = page.getByRole('list', { name: /^Messages with / }).getByRole('listitem');
    this.live = page.getByRole('list', { name: /^Messages with / });
    this.progressButton = page.getByRole('button', { name: 'How’s it going?' });
    this.pending = this.messages.getByText(/is thinking…$|^Still waiting/);
    this.progress = page.getByRole('list', { name: 'Job progress' });
    this.source = this.messages.getByText(/^from saved job states/);
    this.saving = this.messages.getByText('Saving…');
    this.replyStatus = this.messages.getByRole('status').filter({ hasNotText: 'Saving…' });
    this.reason = page.locator('app-reply-status').locator('p, .inline-message__body').first();
    this.changeLimit = page.getByRole('button', { name: 'Change limit' });
    this.finishSetup = page.getByRole('button', { name: 'Set up' });
    this.seeJob = page.getByRole('link', { name: 'See the job' });
    this.earlierButton = page.getByRole('button', { name: 'Show 50 earlier messages' });
    this.earlierFailed = page.getByRole('alert').filter({ hasText: 'Earlier messages didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.emptyState = page.getByText(/^Say hello to /);
  }

  async send(text: string): Promise<void> {
    await this.composer.fill(text);
    await this.sendButton.click();
  }

  /** Holds the next message on its way to the host until the returned function says how it ends. */
  async holdSending(): Promise<(end: 'continue' | 'abort') => void> {
    let held = false;
    let decide!: (end: 'continue' | 'abort') => void;
    const decided = new Promise<'continue' | 'abort'>((resolve) => (decide = resolve));
    const address = '**/api/bots/*/messages';
    await this.page.route(address, async (route) => {
      if (held || route.request().method() !== 'POST') return route.fallback();
      held = true;
      const end = await decided;
      return end === 'abort' ? route.abort() : route.continue();
    });
    return decide;
  }

  async failProgressOnce(): Promise<void> {
    await this.page.route('**/api/bots/*/progress', (route) => route.abort(), { times: 1 });
  }

  message(text: string): Locator {
    return this.messages.filter({ has: this.page.getByText(text, { exact: true }) });
  }

  /** Says that the message did not reach the owner's other channel. */
  undelivered(text: string): Locator {
    return this.message(text).getByRole('status');
  }

  deliverAgain(text: string): Locator {
    return this.message(text).getByRole('button', { name: 'Try again' });
  }

  /** Makes the next request for earlier messages fail. */
  async failEarlierOnce(): Promise<void> {
    await this.page.route('**/api/bots/*/messages?before=*', (route) => route.abort(), { times: 1 });
  }

  /** Milliseconds from a key press to the frame that shows it. */
  async typingDelay(key: string): Promise<number> {
    await this.composer.focus();
    await this.composer.evaluate((field) => {
      const state = window as unknown as { shownAfter: Promise<number> };
      state.shownAfter = new Promise((resolve) => {
        let pressed = 0;
        field.addEventListener('keydown', () => (pressed = performance.now()), { once: true });
        field.addEventListener(
          'input',
          () => requestAnimationFrame(() => setTimeout(() => resolve(performance.now() - pressed))),
          { once: true },
        );
      });
    });
    await this.page.keyboard.press(key);
    return this.page.evaluate(
      () => (window as unknown as { shownAfter: Promise<number> }).shownAfter,
    );
  }
}
