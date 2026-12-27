import { DatePipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { FormField as BoundField, form, maxLength, submit } from '@angular/forms/signals';
import {
  Alert,
  AlertActions,
  Badge,
  Button,
  Chat,
  ChatMessage,
  EmptyState,
  FormField,
  Skeleton,
  Textarea,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { ChatApi } from '../chat-api';
import { type Message } from '../message';
import { type TranscriptPage } from '../transcript-page';

const LONGEST = 4000;

@Component({
  selector: 'app-chat-page',
  templateUrl: './chat-page.html',
  styleUrl: './chat-page.scss',
  imports: [
    Alert,
    AlertActions,
    Badge,
    BoundField,
    Button,
    Chat,
    ChatMessage,
    DatePipe,
    EmptyState,
    FormField,
    Skeleton,
    Textarea,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChatPage {
  private readonly api = inject(ChatApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();

  protected readonly bot = inject(BotsApi).one(() => this.botId());
  protected readonly latest = this.api.latest(() => this.botId());

  /** Every message seen so far; newer pages add to it, so loading earlier ones leaves no gap. */
  protected readonly messages = linkedSignal<
    { botId: string; page: TranscriptPage | undefined },
    readonly Message[]
  >({
    source: () => ({
      botId: this.botId(),
      page: this.latest.hasValue() ? this.latest.value() : undefined,
    }),
    computation: ({ botId, page }, previous) => {
      const seen = previous?.source.botId === botId ? previous.value : [];
      const known = new Set(seen.map((message) => message.id));
      return [...seen, ...(page?.items ?? []).filter((message) => !known.has(message.id))];
    },
  });
  private readonly earlierMore = linkedSignal<string, boolean | null>({
    source: this.botId,
    computation: () => null,
  });
  protected readonly more = computed(
    () => this.earlierMore() ?? (this.latest.hasValue() && this.latest.value().more),
  );
  private readonly draft = linkedSignal({ source: this.botId, computation: () => ({ text: '' }) });
  protected readonly composer = form(this.draft, (path) => {
    maxLength(path.text, LONGEST, { message: '4,000 characters at most.' });
  });
  protected readonly notSent = linkedSignal({ source: this.botId, computation: () => false });
  protected readonly canSend = computed(
    () =>
      this.draft().text.trim().length > 0 && this.composer().valid() && this.connection.reachable(),
  );

  constructor() {
    reloadOnChange(this.latest, () => this.connection.revision('messages'));
    reloadOnChange(this.latest, () => this.connection.revision('health'));
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
  }

  protected author(message: Message, botName: string): string {
    return message.sender === 'Owner' ? 'You' : message.sender === 'Bot' ? botName : 'Tutti Bot';
  }

  protected send(event: Event): void {
    event.preventDefault();
    if (!this.canSend()) return;
    const botId = this.botId();
    this.notSent.set(false);
    void submit(this.composer, async () => {
      try {
        await firstValueFrom(this.api.send(botId, this.draft().text));
      } catch {
        this.notSent.set(true);
        return;
      }
      this.draft.set({ text: '' });
      this.latest.reload();
    });
  }

  protected showEarlier(): void {
    const botId = this.botId();
    this.api.before(botId, this.messages()[0].id).subscribe((page) => {
      if (botId !== this.botId()) return;
      this.messages.update((shown) => [...page.items, ...shown]);
      this.earlierMore.set(page.more);
    });
  }
}
