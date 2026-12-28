import { formatDate } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  LOCALE_ID,
  computed,
  inject,
  input,
  linkedSignal,
} from '@angular/core';
import { Button, Card, Icon, InlineMessage, Skeleton } from '@tutti/components';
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
  imports: [Button, Card, ChatComposer, ChatTranscript, Icon, InlineMessage, ReplyStatus, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChatPage {
  private readonly api = inject(ChatApi);
  private readonly locale = inject(LOCALE_ID);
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
      // One that is read again may have been delivered since.
      const fresh = new Map((page?.items ?? []).map((message) => [message.id, message]));
      const kept = seen.map((message) => fresh.get(message.id) ?? message);
      for (const { id } of seen) fresh.delete(id);
      return [...kept, ...fresh.values()];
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
  /** What the reply waits for, while one is to come. */
  protected readonly waiting = computed(() => {
    const reply = this.latest.hasValue() ? this.latest.value().reply : null;
    if (!reply?.pending) return null;
    return reply.queuedSince
      ? `Still waiting in Tutti’s queue since ${formatDate(reply.queuedSince, 'HH:mm', this.locale)}: “${reply.detail}”`
      : `${this.bot.value()?.name} is thinking…`;
  });
  protected readonly asking = linkedSignal({ source: this.botId, computation: () => false });
  protected readonly notRead = linkedSignal({ source: this.botId, computation: () => false });
  protected readonly notSent = linkedSignal({ source: this.botId, computation: () => false });

  constructor() {
    reloadOnChange(this.latest, () => this.connection.revision('messages'));
    reloadOnChange(this.latest, () => this.connection.revision('health'));
    // Tutti can say later why the reply waits.
    reloadOnChange(this.latest, () => this.connection.revision('work'));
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
        this.show(message);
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

  protected deliverAgain({ id }: Message): void {
    this.api
      .deliver(this.botId(), id)
      .subscribe({ complete: () => this.latest.reload(), error: () => this.latest.reload() });
  }

  protected askProgress(): void {
    if (this.asking()) return;
    const botId = this.botId();
    this.asking.set(true);
    this.notRead.set(false);
    this.api.progress(botId).subscribe({
      next: (answer) => {
        if (botId !== this.botId()) return;
        this.asking.set(false);
        this.show(answer);
      },
      error: () => {
        if (botId !== this.botId()) return;
        this.asking.set(false);
        this.notRead.set(true);
      },
    });
  }

  private show(message: Message): void {
    this.messages.update((shown) =>
      shown.some(({ id }) => id === message.id) ? shown : [...shown, message],
    );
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
