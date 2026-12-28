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
import { type Memory } from '../memory';
import { MemoriesApi } from '../memories-api';

/** Asks before a memory is erased. */
@Component({
  selector: 'app-delete-memory-dialog',
  templateUrl: './delete-memory-dialog.html',
  styleUrl: './delete-memory-dialog.scss',
  imports: [Button, Dialog, DialogFooter, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeleteMemoryDialog {
  private readonly api = inject(MemoriesApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  readonly botName = input.required<string>();
  /** The memory to delete; null while nothing is asked. */
  readonly memory = input.required<Memory | null>();
  readonly closed = output<void>();
  readonly deleted = output<Memory>();

  protected readonly busy = signal(false);
  protected readonly failed = linkedSignal({ source: this.memory, computation: () => false });

  protected async delete(): Promise<void> {
    const memory = this.memory();
    if (!memory || this.busy()) return;
    this.failed.set(false);
    this.busy.set(true);
    try {
      await firstValueFrom(this.api.delete(this.botId(), memory.id));
      this.deleted.emit(memory);
    } catch {
      this.failed.set(true);
    } finally {
      this.busy.set(false);
    }
  }
}
