import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, model, output, signal } from '@angular/core';
import {
  FormField as BoundField,
  form,
  submit,
  type ValidationError,
} from '@angular/forms/signals';
import {
  Alert,
  Button,
  Dialog,
  DialogFooter,
  FormField,
  TextField,
  Textarea,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { BotsApi } from '../bots-api';
import { type FieldErrors } from '../../../shared/field-errors';
import { type NewBot } from '../new-bot';

const EMPTY: NewBot = { name: '', purpose: '' };

@Component({
  selector: 'app-bot-create-dialog',
  templateUrl: './bot-create-dialog.html',
  styleUrl: './bot-create-dialog.scss',
  imports: [Alert, BoundField, Button, Dialog, DialogFooter, FormField, TextField, Textarea],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotCreateDialog {
  private readonly api = inject(BotsApi);
  protected readonly connection = inject(HostConnection);

  readonly open = model(false);
  readonly created = output<void>();

  private readonly bot = signal<NewBot>(EMPTY);
  protected readonly form = form(this.bot);
  protected readonly failed = signal(false);

  /** The next opening starts empty. */
  protected close(): void {
    this.open.set(false);
    this.failed.set(false);
    this.form().reset(EMPTY);
  }

  protected create(): void {
    this.failed.set(false);
    void submit(this.form, async () => {
      try {
        await firstValueFrom(this.api.create(this.bot()));
      } catch (error) {
        return this.refused(error as HttpErrorResponse);
      }
      this.close();
      this.created.emit();
      return undefined;
    });
  }

  /** What the host says about a field stays on it until the field changes. */
  private refused(error: HttpErrorResponse): ValidationError.WithFieldTree[] | undefined {
    const errors: FieldErrors | undefined = error.status === 400 ? error.error?.errors : undefined;
    if (!errors) {
      this.failed.set(true);
      return undefined;
    }
    return (['name', 'purpose'] as const).flatMap((field) =>
      (errors[field] ?? []).map((message) => ({
        kind: 'refused',
        message,
        fieldTree: this.form[field],
      })),
    );
  }
}
