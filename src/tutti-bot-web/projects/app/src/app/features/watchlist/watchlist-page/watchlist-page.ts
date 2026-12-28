import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import {
  Badge,
  Button,
  Card,
  EmptyState,
  InlineMessage,
  InlineStatus,
  List,
  ListItem,
  Skeleton,
  ToastService,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { when } from '../../../shared/when';
import { BotsApi } from '../../bots/bots-api';
import { AddWatchDialog } from '../add-watch-dialog/add-watch-dialog';
import { StopWatchingDialog } from '../stop-watching-dialog/stop-watching-dialog';
import { WatchItemDrawer } from '../watch-item-drawer/watch-item-drawer';
import { type WatchItem } from '../watch-item';
import { money, site } from '../watch-words';
import { WatchlistApi } from '../watchlist-api';

/** What a bot checks again on a schedule, each with its last price, where it is from and when it was read. */
@Component({
  selector: 'app-watchlist-page',
  templateUrl: './watchlist-page.html',
  styleUrl: './watchlist-page.scss',
  imports: [
    AddWatchDialog,
    Badge,
    Button,
    Card,
    EmptyState,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
    Skeleton,
    StopWatchingDialog,
    WatchItemDrawer,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WatchlistPage {
  private readonly api = inject(WatchlistApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();

  private readonly bot = inject(BotsApi).one(() => this.botId());
  protected readonly botName = computed(() =>
    this.bot.hasValue() ? this.bot.value().name : 'the bot',
  );
  protected readonly items = this.api.list(() => this.botId());
  protected readonly state = loadState(this.items);
  protected readonly chosenId = linkedSignal<string, string | null>({
    source: this.botId,
    computation: () => null,
  });
  protected readonly chosen = computed(() => {
    const items = this.items.hasValue() ? this.items.value() : [];
    return items.find(({ id }) => id === this.chosenId()) ?? null;
  });
  protected readonly adding = signal(false);
  /** The item the owner is asked about before it is removed. */
  protected readonly stopping = signal<WatchItem | null>(null);
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');
  /** The last price of each item the page has shown. */
  private known = new Map<string, string | undefined>();

  constructor() {
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
    reloadOnChange(this.items, () => this.connection.revision('bots'));
    effect(() => {
      const items = this.items.hasValue() ? this.items.value() : null;
      if (items) untracked(() => this.announce(items));
    });
  }

  protected meta({ prices: [last], unconfirmed }: WatchItem): string {
    const price = last
      ? `${money(last)} · seen ${when(new Date(last.readAt))} on ${site(last.source)}`
      : 'No price yet';
    return unconfirmed ? `${price} · added after reading outside text` : price;
  }

  protected added(item: WatchItem): void {
    this.items.reload();
    this.toasts.show({
      tone: 'success',
      title: 'Added to the watchlist',
      text: `First check ${when(new Date(item.nextCheckAt))}.`,
    });
  }

  protected stopped(item: WatchItem): void {
    this.stopping.set(null);
    this.chosenId.set(null);
    this.items.update((items) => items?.filter(({ id }) => id !== item.id));
    // The row that opened the drawer is gone.
    this.heading().nativeElement.focus();
    this.toasts.show({ title: 'Stopped watching' });
  }

  protected confirmed(): void {
    this.items.reload();
    this.toasts.show({ tone: 'success', title: 'Item confirmed' });
  }

  /** Says when a price at the target arrives while the page is open. */
  private announce(items: readonly WatchItem[]): void {
    for (const { id, description, prices, target, atTarget } of items) {
      const [last] = prices;
      if (!this.known.has(id) || this.known.get(id) === last?.id || !atTarget || !target) continue;
      this.toasts.show({
        tone: 'success',
        title: `${description} now ${money(last)}`,
        text: `At or below your ${money(target)} target.`,
        action: 'See price',
        onAction: () => this.chosenId.set(id),
      });
    }
    this.known = new Map(items.map(({ id, prices }) => [id, prices[0]?.id]));
  }
}
