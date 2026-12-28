import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  inject,
  input,
  linkedSignal,
  output,
  signal,
  viewChild,
} from '@angular/core';
import {
  Badge,
  Button,
  Card,
  DescriptionList,
  Drawer,
  DrawerFooter,
  DrawerSection,
  Fact,
  InlineMessage,
  List,
  ListItem,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { when } from '../../../shared/when';
import { type WatchItem } from '../watch-item';
import { capital, money, page } from '../watch-words';
import { WatchlistApi } from '../watchlist-api';

/** One watched item with every price found for it, each with its time and the page it is from (L2-026). */
@Component({
  selector: 'app-watch-item-drawer',
  templateUrl: './watch-item-drawer.html',
  styleUrl: './watch-item-drawer.scss',
  imports: [
    Badge,
    Button,
    Card,
    DescriptionList,
    Drawer,
    DrawerFooter,
    DrawerSection,
    Fact,
    InlineMessage,
    List,
    ListItem,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WatchItemDrawer {
  private readonly api = inject(WatchlistApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  readonly botName = input.required<string>();
  /** The item to show; null keeps the drawer closed. */
  readonly item = input.required<WatchItem | null>();
  readonly closed = output<void>();
  readonly confirmed = output<void>();
  /** Asks to stop watching the item. */
  readonly stop = output<void>();

  private readonly facts = viewChild<unknown, ElementRef<HTMLElement>>('facts', {
    read: ElementRef,
  });
  protected readonly money = money;
  protected readonly page = page;
  protected readonly eyebrow = computed(
    () => `${this.botName()} · checked ${this.item()?.interval.toLowerCase() ?? ''}`,
  );
  protected readonly confirming = signal(false);
  protected readonly refused = linkedSignal({
    source: () => this.item()?.id,
    computation: () => false,
  });

  protected time(at: string): string {
    return capital(when(new Date(at)));
  }

  protected async confirm(item: WatchItem): Promise<void> {
    if (this.confirming()) return;
    this.confirming.set(true);
    this.refused.set(false);
    try {
      await firstValueFrom(this.api.confirm(this.botId(), item.id));
      // The button goes away with the warning.
      this.facts()?.nativeElement.focus();
      this.confirmed.emit();
    } catch {
      this.refused.set(true);
    } finally {
      this.confirming.set(false);
    }
  }
}
