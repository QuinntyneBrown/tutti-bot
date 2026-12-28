import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  input,
  model,
  output,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import {
  Button,
  Dialog,
  DialogFooter,
  FormField,
  FormRow,
  InlineMessage,
  Select,
  TextField,
  type SelectOption,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { type WatchItem } from '../watch-item';
import { WatchlistApi } from '../watchlist-api';

const EMPTY = { description: '', url: '', interval: 'Daily', targetPrice: '', currency: 'GBP' };
const INTERVALS: readonly SelectOption[] = [
  { value: 'Hourly' },
  { value: 'Daily' },
  { value: 'Weekly' },
];
const CURRENCIES: readonly SelectOption[] = [{ value: 'GBP' }, { value: 'EUR' }, { value: 'USD' }];

/** Adds an item to a bot's watchlist. A refused or failed save keeps the dialog and its entries. */
@Component({
  selector: 'app-add-watch-dialog',
  templateUrl: './add-watch-dialog.html',
  styleUrl: './add-watch-dialog.scss',
  imports: [
    BoundField,
    Button,
    Dialog,
    DialogFooter,
    FormField,
    FormRow,
    InlineMessage,
    Select,
    TextField,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AddWatchDialog {
  private readonly api = inject(WatchlistApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  readonly open = model(false);
  readonly added = output<WatchItem>();

  private readonly typed = signal(EMPTY);
  protected readonly form = form(this.typed);
  protected readonly intervals = INTERVALS;
  protected readonly currencies = CURRENCIES;
  protected readonly failed = signal(false);

  /** The next opening starts empty. */
  protected close(): void {
    this.open.set(false);
    this.failed.set(false);
    this.form().reset(EMPTY);
  }

  protected add(): void {
    this.failed.set(false);
    void submit(this.form, async () => {
      const { interval, ...text } = this.typed();
      let item: WatchItem;
      try {
        item = await firstValueFrom(
          this.api.add(this.botId(), { ...text, interval: interval as WatchItem['interval'] }),
        );
      } catch (error) {
        const { description, url, targetPrice } = this.form;
        const errors = refusedFields(error as HttpErrorResponse, { description, url, targetPrice });
        this.failed.set(!errors);
        return errors;
      }
      this.close();
      this.added.emit(item);
      return undefined;
    });
  }
}
