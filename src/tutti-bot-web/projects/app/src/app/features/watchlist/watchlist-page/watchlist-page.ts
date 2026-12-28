import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
  untracked,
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
    Badge,
    Button,
    Card,
    EmptyState,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
    Skeleton,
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
