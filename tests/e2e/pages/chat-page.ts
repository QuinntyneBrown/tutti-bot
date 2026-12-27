import { type Locator, type Page } from '@playwright/test';

export class ChatPage {
  readonly heading: Locator;
  readonly composer: Locator;
  readonly sendButton: Locator;
  readonly replyStatus: Locator;
  private readonly messages: Locator;

  constructor(page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.composer = page.getByRole('textbox', { name: /^Message to / });
    this.sendButton = page.getByRole('button', { name: 'Send' });
    this.messages = page.getByRole('list', { name: /^Messages with / }).getByRole('listitem');
    this.replyStatus = this.messages.getByRole('status');
  }

  async send(text: string): Promise<void> {
    await this.composer.fill(text);
    await this.sendButton.click();
  }

  message(text: string): Locator {
    return this.messages.filter({ has: this.messages.page().getByText(text, { exact: true }) });
  }
}
