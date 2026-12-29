import { httpResource } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  inject,
  input,
  linkedSignal,
  viewChild,
} from '@angular/core';
import {
  Badge,
  Button,
  Card,
  EmptyState,
  Icon,
  IconButton,
  InlineMessage,
  KindTag,
  List,
  ListItem,
  Pagination,
  Skeleton,
  ToastService,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { BotPicker } from '../../../shared/bot-picker/bot-picker';
import { type LoadState } from '../../../shared/load-state';
import { pageCount, pageRange } from '../../../shared/page-listing';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { shortDay } from '../../../shared/short-day';
import { type HealthResponse } from '../../health/health-response';
import { BotsApi } from '../../bots/bots-api';
import { CorrectMemoryDialog } from '../correct-memory-dialog/correct-memory-dialog';
import { DeleteMemoryDialog } from '../delete-memory-dialog/delete-memory-dialog';
import { MemoriesApi } from '../memories-api';
import { type Memory } from '../memory';
import { type MemoryListing } from '../memory-listing';

/** What a bot keeps from its conversations, each with its type, where it is from and when. */
@Component({
  selector: 'app-memories-page',
  templateUrl: './memories-page.html',
  styleUrl: './memories-page.scss',
  imports: [
    Badge,
    BotPicker,
    Button,
    Card,
    CorrectMemoryDialog,
    DeleteMemoryDialog,
    EmptyState,
    Icon,
    IconButton,
    InlineMessage,
    KindTag,
    List,
    ListItem,
    Pagination,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MemoriesPage {
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  protected readonly pageRange = pageRange;
  protected readonly pageCount = pageCount;

  readonly botId = input.required<string>();

  private readonly bot = inject(BotsApi).one(() => this.botId());
  private readonly health = httpResource<HealthResponse>(() => '/api/health');
  protected readonly indexingDelayed = computed(() =>
    this.health.hasValue() && !this.health.value().embedding.available
      ? this.health.value().embedding
      : null,
  );
  protected readonly botName = computed(() =>
    this.bot.hasValue() ? this.bot.value().name : 'the bot',
  );
  protected readonly page = linkedSignal({ source: this.botId, computation: () => 1 });
  protected readonly memories = inject(MemoriesApi).list(
    () => this.botId(),
    () => this.page(),
  );
  /** The page read last, which stays while the next one is read, but not for another bot. */
  private readonly read = linkedSignal<
    { botId: string; listing?: MemoryListing },
    { botId: string; listing?: MemoryListing }
  >({
    source: () => ({
      botId: this.botId(),
      listing: this.memories.hasValue() ? this.memories.value() : undefined,
    }),
    computation: (now, before) =>
      now.listing || before?.value.botId !== now.botId ? now : before.value,
  });
  protected readonly state = computed<LoadState<MemoryListing>>(() => {
    const { listing } = this.read();
    if (this.memories.error()) return { kind: 'failed' };
    if (!listing) return { kind: 'loading' };
    return listing.total === 0 ? { kind: 'empty' } : { kind: 'content', value: listing };
  });
  /** The memory whose text the owner puts right. */
  protected readonly correcting = linkedSignal<string, Memory | null>({
    source: this.botId,
    computation: () => null,
  });
  /** The memory the owner is asked about before it is erased. */
  protected readonly deleting = linkedSignal<string, Memory | null>({
    source: this.botId,
    computation: () => null,
  });
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');

  constructor() {
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
    reloadOnChange(this.memories, () => this.connection.revision('memories'));
    reloadOnChange(this.health, () => this.connection.revision('health'));
  }

  protected turn(page: number): void {
    this.page.set(page);
    // The buttons are below the list, and reading goes on at its top.
    this.heading().nativeElement.scrollIntoView();
  }

  protected corrected(): void {
    this.correcting.set(null);
    this.memories.reload();
    this.toasts.show({
      tone: 'success',
      title: 'Memory corrected',
      text: 'Marked as corrected by you.',
    });
  }

  protected deleted(memory: Memory): void {
    this.deleting.set(null);
    this.memories.update(
      (listing) =>
        listing && {
          ...listing,
          items: listing.items.filter(({ id }) => id !== memory.id),
          total: listing.total - 1,
        },
    );
    this.memories.reload();
    // The row that opened the dialog is gone.
    this.heading().nativeElement.focus();
    this.toasts.show({
      title: 'Memory deleted',
      text: 'It won’t be recalled or extracted again.',
    });
  }

  protected meta(memory: Memory): string {
    const [created, updated] = [memory.createdAt, memory.updatedAt].map((at) =>
      shortDay(new Date(at)),
    );
    return `${this.source(memory)} · created ${created} · updated ${updated}`;
  }

  private source({ origin, saidAt }: Memory): string {
    switch (origin) {
      case 'Message':
        return 'From your message';
      case 'WhatsApp':
        return 'From your WhatsApp message';
      case 'Chat':
        return 'From a chat with you';
      case 'Meeting':
        return saidAt ? `From a meeting on ${shortDay(new Date(saidAt))}` : 'From a meeting';
      case 'Unknown':
        return 'From a message that is gone';
    }
  }
}
