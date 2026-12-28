import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { Button, Dialog, DialogFooter, InlineMessage } from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type Approval } from '../approval';
import { ApprovalsApi } from '../approvals-api';

/** Asks before an email that may have arrived is requested a second time (L2-038). It sends nothing itself. */
@Component({
  selector: 'app-send-again-dialog',
  templateUrl: './send-again-dialog.html',
  styleUrl: './send-again-dialog.scss',
  imports: [Button, Dialog, DialogFooter, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SendAgainDialog {
  private readonly api = inject(ApprovalsApi);
  protected readonly connection = inject(HostConnection);

  /** The one whose outcome is unclear; null while nothing is asked. */
  readonly approval = input.required<Approval | null>();
  readonly closed = output<void>();
  /** The new request, which waits for its own approval. */
  readonly asked = output<Approval>();

  protected readonly to = computed(() => this.approval()?.values['to']);
  protected readonly busy = signal(false);
  protected readonly failed = linkedSignal({ source: this.approval, computation: () => false });

  protected async ask(): Promise<void> {
    const approval = this.approval();
    if (!approval || this.busy()) return;
    this.failed.set(false);
    this.busy.set(true);
    try {
      this.asked.emit(await firstValueFrom(this.api.tryAgain(approval)));
    } catch {
      this.failed.set(true);
    } finally {
      this.busy.set(false);
    }
  }
}
