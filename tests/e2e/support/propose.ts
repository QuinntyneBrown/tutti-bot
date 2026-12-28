import { expect, type Page } from '@playwright/test';
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { type TuttiBot } from './tutti-bot';

/** Creates a bot whose first answer proposes these actions. */
export async function propose(
  page: Page,
  tuttiBot: TuttiBot,
  ...actions: { kind: string; values: object; reason: string }[]
): Promise<void> {
  const bots = new BotsPage(page);
  const chat = new ChatPage(page);
  await tuttiBot.propose(...actions);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Do it');
  await expect(chat.message('Do it')).toBeVisible();
}
