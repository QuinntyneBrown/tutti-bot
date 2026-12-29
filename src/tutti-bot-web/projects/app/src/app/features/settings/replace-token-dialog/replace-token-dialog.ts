import { type HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, input, model, output, signal } from '@angular/core';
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
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { SettingsApi } from '../settings-api';

interface TokenDraft {
  readonly token: string;
}

const EMPTY: TokenDraft = { token: '' };

@Component({
  selector: 'app-replace-token-dialog',
  templateUrl: './replace-token-dialog.html',
  styleUrl: './replace-token-dialog.scss',
  imports: [BoundField, Button, Dialog, DialogFooter, FormField, InlineMessage, TextField],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReplaceTokenDialog {
  private readonly api = inject(SettingsApi);
  protected readonly connection = inject(HostConnection);

  readonly address = input.required<string>();
  readonly open = model(false);
  readonly replaced = output<void>();

  private readonly draft = signal<TokenDraft>(EMPTY);
  protected readonly form = form(this.draft);
  protected readonly failed = signal(false);

  protected close(): void {
    if (this.form().submitting()) return;
    this.resetAndClose();
  }

  protected save(): void {
    this.failed.set(false);
    void submit(this.form, async () => {
      try {
        await firstValueFrom(this.api.replaceEngineToken(this.address(), this.draft().token));
      } catch (error) {
        return this.refused(error as HttpErrorResponse);
      }
      this.resetAndClose();
      this.replaced.emit();
      return undefined;
    });
  }

  private resetAndClose(): void {
    this.open.set(false);
    this.failed.set(false);
    this.form().reset(EMPTY);
  }

  private refused(error: HttpErrorResponse): ValidationError.WithFieldTree[] | undefined {
    const errors = refusedFields(error, { token: this.form.token });
    if (!errors) this.failed.set(true);
    return errors;
  }
}
