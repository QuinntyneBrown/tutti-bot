import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import {
  Button,
  Dialog,
  DialogFooter,
  FormField,
  InlineMessage,
  Textarea,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { MemoriesApi } from '../memories-api';
import { type Memory } from '../memory';

/** Changes what a bot remembers. A refused or failed save keeps the dialog and its text. */
@Component({
  selector: 'app-correct-memory-dialog',
  templateUrl: './correct-memory-dialog.html',
  styleUrl: './correct-memory-dialog.scss',
  imports: [BoundField, Button, Dialog, DialogFooter, FormField, InlineMessage, Textarea],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CorrectMemoryDialog {
  private readonly api = inject(MemoriesApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  /** The memory to correct; null while none is. */
  readonly memory = input.required<Memory | null>();
  readonly closed = output<void>();
  readonly saved = output<void>();

  protected readonly form = form(linkedSignal(() => ({ text: this.memory()?.text ?? '' })));
  protected readonly failed = signal(false);

  protected close(): void {
    this.clear();
    this.closed.emit();
  }

  protected save(): void {
    const memory = this.memory();
    if (!memory) return;
    this.failed.set(false);
    void submit(this.form, async () => {
      try {
        const text = this.form.text().value();
        await firstValueFrom(this.api.correct(this.botId(), memory.id, text));
      } catch (error) {
        const errors = refusedFields(error as HttpErrorResponse, { text: this.form.text });
        this.failed.set(!errors);
        return errors;
      }
      this.clear();
      this.saved.emit();
      return undefined;
    });
  }

  /** The next opening starts without what was said of this one. */
  private clear(): void {
    this.failed.set(false);
    this.form().reset();
  }
}
