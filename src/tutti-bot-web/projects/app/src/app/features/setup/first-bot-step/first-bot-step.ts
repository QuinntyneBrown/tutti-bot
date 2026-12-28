import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, output, signal } from '@angular/core';
import {
  FormField as BoundField,
  form,
  readonly,
  submit,
  type ValidationError,
} from '@angular/forms/signals';
import {
  Button,
  Form,
  FormActions,
  FormField,
  Icon,
  InlineMessage,
  TextField,
  Textarea,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { refusedFields } from '../../../shared/refused-fields';
import { type Bot } from '../../bots/bot';
import { BotsApi } from '../../bots/bots-api';
import { type NewBot } from '../../bots/new-bot';

@Component({
  selector: 'app-first-bot-step',
  templateUrl: './first-bot-step.html',
  styleUrl: './first-bot-step.scss',
  imports: [
    BoundField,
    Button,
    Form,
    FormActions,
    FormField,
    Icon,
    InlineMessage,
    TextField,
    Textarea,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FirstBotStep {
  private readonly api = inject(BotsApi);

  readonly created = output<Bot>();

  private readonly bot = signal<NewBot>({ name: '', purpose: '' });
  protected readonly creating = signal(false);
  protected readonly failed = signal(false);
  protected readonly form = form(this.bot, (path) => {
    readonly(path, () => this.creating());
  });

  protected create(): void {
    if (this.creating()) return;
    this.failed.set(false);
    void submit(this.form, async () => {
      this.creating.set(true);
      try {
        this.created.emit(await firstValueFrom(this.api.create(this.bot())));
        return undefined;
      } catch (error) {
        return this.refused(error as HttpErrorResponse);
      } finally {
        this.creating.set(false);
      }
    });
  }

  /** What the host says about a field stays on it until the field changes. */
  private refused(error: HttpErrorResponse): ValidationError.WithFieldTree[] | undefined {
    const errors = refusedFields(error, { name: this.form.name, purpose: this.form.purpose });
    if (!errors) this.failed.set(true);
    return errors;
  }
}
