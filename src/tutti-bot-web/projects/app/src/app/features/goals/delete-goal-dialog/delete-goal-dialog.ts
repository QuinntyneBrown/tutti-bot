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
import { type Goal } from '../goal';
import { GoalsApi } from '../goals-api';

/** Asks before a goal and its notes are gone. */
@Component({
  selector: 'app-delete-goal-dialog',
  templateUrl: './delete-goal-dialog.html',
  styleUrl: './delete-goal-dialog.scss',
  imports: [Button, Dialog, DialogFooter, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeleteGoalDialog {
  private readonly api = inject(GoalsApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  /** The goal to delete; null while nothing is asked. */
  readonly goal = input.required<Goal | null>();
  readonly closed = output<void>();
  readonly deleted = output<void>();

  protected readonly busy = signal(false);
  protected readonly failed = linkedSignal({ source: this.goal, computation: () => false });

  protected async delete(): Promise<void> {
    const goal = this.goal();
    if (!goal || this.busy()) return;
    this.failed.set(false);
    this.busy.set(true);
    try {
      await firstValueFrom(this.api.delete(this.botId(), goal.id));
      this.deleted.emit();
    } catch {
      this.failed.set(true);
    } finally {
      this.busy.set(false);
    }
  }
}
