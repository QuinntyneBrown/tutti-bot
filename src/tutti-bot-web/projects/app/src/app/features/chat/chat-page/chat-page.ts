import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { Button, Card, InlineMessage, Skeleton } from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { ChatApi } from '../chat-api';
import { ChatComposer } from '../chat-composer/chat-composer';
import { ChatTranscript } from '../chat-transcript/chat-transcript';
import { type EarlierState } from '../earlier-state';
import { type Message } from '../message';
import { ReplyStatus } from '../reply-status/reply-status';
import { type SavingMessage } from '../saving-message';
import { type TranscriptPage } from '../transcript-page';

@Component({
  selector: 'app-chat-page',
  templateUrl: './chat-page.html',
  styleUrl: './chat-page.scss',
  imports: [Button, Card, ChatComposer, ChatTranscript, InlineMessage, ReplyStatus, Skeleton],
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
  protected readonly earlierState = linkedSignal<string, EarlierState>({
    source: this.botId,
    computation: () => 'idle',
  });
  protected readonly more = computed(
    () => this.earlierMore() ?? (this.latest.hasValue() && this.latest.value().more),
  );
  protected readonly draft = linkedSignal({ source: this.botId, computation: () => '' });
  protected readonly saving = linkedSignal<string, SavingMessage | null>({
    source: this.botId,
    computation: () => null,
  });
  protected readonly notSent = linkedSignal({ source: this.botId, computation: () => false });

  constructor() {
    reloadOnChange(this.latest, () => this.connection.revision('messages'));
    reloadOnChange(this.latest, () => this.connection.revision('health'));
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
  }

  protected send(text: string): void {
    const botId = this.botId();
    this.notSent.set(false);
    this.saving.set({ text, at: new Date() });
    this.draft.set('');
    this.api.send(botId, text).subscribe({
      next: (message) => {
        if (botId !== this.botId()) return;
        this.saving.set(null);
        this.messages.update((shown) =>
          shown.some(({ id }) => id === message.id) ? shown : [...shown, message],
        );
        this.latest.reload();
      },
      error: () => {
        if (botId !== this.botId()) return;
        this.saving.set(null);
        this.notSent.set(true);
        // Anything written meanwhile is kept after it.
        this.draft.update((written) => (written ? `${text}\n${written}` : text));
      },
    });
  }

  protected showEarlier(): void {
    if (this.earlierState() === 'loading') return;
    const botId = this.botId();
    this.earlierState.set('loading');
    this.api.before(botId, this.messages()[0].id).subscribe({
      next: (page) => {
        if (botId !== this.botId()) return;
        this.messages.update((shown) => [...page.items, ...shown]);
        this.earlierMore.set(page.more);
        this.earlierState.set('idle');
      },
      error: () => {
        if (botId === this.botId()) this.earlierState.set('failed');
      },
    });
  }
}
