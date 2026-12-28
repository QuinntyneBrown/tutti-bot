import { type Locator, type Page } from '@playwright/test';

export class ChatPage {
  readonly heading: Locator;
  readonly composer: Locator;
  readonly sendButton: Locator;
  readonly replyStatus: Locator;
  /** The status under a message that is not saved yet. */
  readonly saving: Locator;
  readonly emptyState: Locator;
  private readonly messages: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.composer = page.getByRole('textbox', { name: /^Message to / });
    this.sendButton = page.getByRole('button', { name: 'Send' });
    this.messages = page.getByRole('list', { name: /^Messages with / }).getByRole('listitem');
    this.saving = this.messages.getByText('Saving…');
    this.replyStatus = this.messages.getByRole('status').filter({ hasNotText: 'Saving…' });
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

  message(text: string): Locator {
    return this.messages.filter({ has: this.page.getByText(text, { exact: true }) });
  }
}
