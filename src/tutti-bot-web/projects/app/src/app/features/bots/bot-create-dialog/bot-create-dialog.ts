import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  model,
  output,
  signal,
} from '@angular/core';
import {
  FormField as BoundField,
  form,
  submit,
  type ValidationError,
} from '@angular/forms/signals';
import {
  Button,
  Dialog,
  DialogFooter,
  FormField,
  InlineMessage,
  TextField,
  Textarea,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type Bot } from '../bot';
import { BotsApi } from '../bots-api';
import { refusedFields } from '../../../shared/refused-fields';
import { type NewBot } from '../new-bot';

const EMPTY: NewBot = { name: '', purpose: '' };

@Component({
  selector: 'app-bot-create-dialog',
  templateUrl: './bot-create-dialog.html',
  styleUrl: './bot-create-dialog.scss',
  imports: [
    BoundField,
    Button,
    Dialog,
    DialogFooter,
    FormField,
    InlineMessage,
    TextField,
    Textarea,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotCreateDialog {
  private readonly api = inject(BotsApi);
  protected readonly connection = inject(HostConnection);

  readonly open = model(false);
  readonly created = output<Bot>();

  private readonly bot = signal<NewBot>(EMPTY);
  protected readonly form = form(this.bot);
  protected readonly failed = signal(false);
  protected readonly wrong = computed(
    () => [this.form.name, this.form.purpose].filter((field) => field().errors().length > 0).length,
  );

  /** The next opening starts empty. */
  protected close(): void {
    this.open.set(false);
    this.failed.set(false);
    this.form().reset(EMPTY);
  }

  protected create(): void {
    this.failed.set(false);
    void submit(this.form, async () => {
      let bot: Bot;
      try {
        bot = await firstValueFrom(this.api.create(this.bot()));
      } catch (error) {
        return this.refused(error as HttpErrorResponse);
      }
      this.close();
      this.created.emit(bot);
      return undefined;
    });
  }

  /** What the host says about a field stays on it until the field changes. */
  private refused(error: HttpErrorResponse): ValidationError.WithFieldTree[] | undefined {
    const errors = refusedFields(error, { name: this.form.name, purpose: this.form.purpose });
    if (!errors) this.failed.set(true);
    return errors;
  }
}
