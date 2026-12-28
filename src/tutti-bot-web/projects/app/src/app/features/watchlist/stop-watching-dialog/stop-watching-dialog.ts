import {
  ChangeDetectionStrategy,
  Component,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { Button, Dialog, DialogFooter, InlineMessage } from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type WatchItem } from '../watch-item';
import { WatchlistApi } from '../watchlist-api';

/** Asks before an item and its prices are gone. */
@Component({
  selector: 'app-stop-watching-dialog',
  templateUrl: './stop-watching-dialog.html',
  styleUrl: './stop-watching-dialog.scss',
  imports: [Button, Dialog, DialogFooter, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StopWatchingDialog {
  private readonly api = inject(WatchlistApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  readonly botName = input.required<string>();
  /** The item to remove; null while nothing is asked. */
  readonly item = input.required<WatchItem | null>();
  readonly closed = output<void>();
  readonly stopped = output<WatchItem>();

  protected readonly busy = signal(false);
  protected readonly failed = linkedSignal({ source: this.item, computation: () => false });

  protected async stop(): Promise<void> {
    const item = this.item();
    if (!item || this.busy()) return;
    this.failed.set(false);
    this.busy.set(true);
    try {
      await firstValueFrom(this.api.stop(this.botId(), item.id));
      this.stopped.emit(item);
    } catch {
      this.failed.set(true);
    } finally {
      this.busy.set(false);
    }
  }
}
