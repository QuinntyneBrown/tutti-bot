import { DatePipe, formatDate } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  LOCALE_ID,
  afterRenderEffect,
  computed,
  inject,
  input,
  output,
  viewChild,
} from '@angular/core';
import {
  Button,
  Card,
  Chat,
  ChatMessage,
  EmptyState,
  InlineMessage,
  InlineStatus,
} from '@tutti/components';
import { type EarlierState } from '../earlier-state';
import { type Message } from '../message';
import { type Progress } from '../progress';
import { ProgressList } from '../progress-list/progress-list';
import { type SavingMessage } from '../saving-message';

/** The messages, oldest first, then the one being saved and the reply to come. Text is only ever bound as text. */
@Component({
  selector: 'app-chat-transcript',
  templateUrl: './chat-transcript.html',
  styleUrl: './chat-transcript.scss',
  imports: [
    Button,
    Card,
    Chat,
    ChatMessage,
    DatePipe,
    EmptyState,
    InlineMessage,
    InlineStatus,
    ProgressList,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '(window:scroll)': 'scrolled()' },
})
export class ChatTranscript {
  readonly botName = input.required<string>();
  readonly messages = input.required<readonly Message[]>();
  readonly more = input(false);
  readonly saving = input<SavingMessage | null>(null);
  /** What the reply to come waits for, or null when none is to come. */
  readonly waiting = input<string | null>(null);
  readonly earlierState = input<EarlierState>('idle');
  readonly earlier = output();
  /** An undelivered message is to be sent once more. */
  readonly again = output<Message>();

  private readonly locale = inject(LOCALE_ID);
  private readonly earlierButton = viewChild<string, ElementRef<HTMLElement>>('earlierButton', {
    read: ElementRef,
  });
  /** What is shown at each end. It changes when messages arrive, not when the same ones are read again. */
  private readonly first = computed(() => this.messages()[0]?.id);
  private readonly last = computed(() => this.saving() ?? this.messages().at(-1)?.id);
  private shown: { first: string | undefined; last: unknown; height: number } | null = null;
  private top = 0;
  private atEnd = true;

  constructor() {
    afterRenderEffect(() => this.keepPlace(this.first(), this.last()));
  }

  /** The newest message stays in view unless the reader has scrolled up; earlier ones push nothing away. */
  private keepPlace(first: string | undefined, last: unknown): void {
    const page = document.documentElement;
    const before = this.shown;
    this.shown = { first, last, height: page.scrollHeight };
    if (before?.last !== last ? this.atEnd || this.saving() !== null : !before) {
      window.scrollTo(0, page.scrollHeight);
    } else if (before && before.first !== first) {
      window.scrollTo(0, this.top + page.scrollHeight - before.height);
    }
  }

  protected scrolled(): void {
    const page = document.documentElement;
    const up = window.scrollY < this.top;
    this.top = window.scrollY;
    this.atEnd = this.top + page.clientHeight >= page.scrollHeight - 50;
    const button = this.earlierButton()?.nativeElement;
    if (
      up &&
      this.earlierState() === 'idle' &&
      button &&
      button.getBoundingClientRect().bottom > 0
    ) {
      this.earlier.emit();
    }
  }

  /** The channel, or what a progress answer was read from. */
  protected sourceOf({ channel, delivery, progress }: Message): string | undefined {
    if (progress) return this.readFrom(progress);
    const other = delivery?.channel ?? channel;
    return other === 'Ui' ? undefined : other;
  }

  protected undelivered({ delivery }: Message): string {
    switch (delivery?.state) {
      case 'Failed':
        return delivery.channel === 'Email'
          ? 'Not delivered by email. It stays here.'
          : 'Not delivered to WhatsApp. It stays here.';
      case 'Unclear':
        return delivery.channel === 'Email'
          ? 'It isn’t clear if the email was sent. It stays here.'
          : 'It isn’t clear if this reached WhatsApp. It stays here.';
      default:
        return '';
    }
  }

  /** The button goes when the message is on its way, so the message takes the focus. */
  protected deliver(event: Event, message: Message): void {
    (event.target as HTMLElement).closest('li')?.focus();
    this.again.emit(message);
  }

  private readFrom({ tuttiStopped, readAt }: Progress): string {
    const saved = 'from saved job states · no model call';
    if (!tuttiStopped) return saved;
    return readAt
      ? `${saved} · Tutti is stopped, read at ${formatDate(readAt, 'HH:mm', this.locale)}`
      : `${saved} · Tutti is stopped`;
  }

  protected author(message: Message): string {
    return message.sender === 'Owner'
      ? 'You'
      : message.sender === 'Bot'
        ? this.botName()
        : 'Tutti Bot';
  }
}
