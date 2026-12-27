import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  linkedSignal,
  model,
  output,
} from '@angular/core';
import {
  Alert,
  Button,
  Dialog,
  DialogFooter,
  FormField,
  TextField,
  Textarea,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { BotsApi } from '../bots-api';
import { type FieldErrors } from '../field-errors';

@Component({
  selector: 'app-bot-create-dialog',
  templateUrl: './bot-create-dialog.html',
  styleUrl: './bot-create-dialog.scss',
  imports: [Alert, Button, Dialog, DialogFooter, FormField, TextField, Textarea],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotCreateDialog {
  private readonly api = inject(BotsApi);
  protected readonly connection = inject(HostConnection);

  readonly open = model(false);
  readonly created = output<void>();

  // Each opening starts empty.
  protected readonly name = linkedSignal({ source: this.open, computation: () => '' });
  protected readonly purpose = linkedSignal({ source: this.open, computation: () => '' });
  protected readonly errors = linkedSignal<boolean, FieldErrors>({
    source: this.open,
    computation: () => ({}),
  });
  protected readonly failed = linkedSignal({ source: this.open, computation: () => false });
  protected readonly busy = linkedSignal({ source: this.open, computation: () => false });
  protected readonly nameError = computed(() => this.errors()['name']?.join(' ') ?? '');
  protected readonly purposeError = computed(() => this.errors()['purpose']?.join(' ') ?? '');

  protected create(): void {
    this.busy.set(true);
    this.failed.set(false);
    this.errors.set({});
    this.api.create({ name: this.name(), purpose: this.purpose() }).subscribe({
      next: () => {
        this.open.set(false);
        this.created.emit();
      },
      error: (error: HttpErrorResponse) => {
        this.busy.set(false);
        if (error.status === 400 && error.error?.errors) this.errors.set(error.error.errors);
        else this.failed.set(true);
      },
    });
  }
}
