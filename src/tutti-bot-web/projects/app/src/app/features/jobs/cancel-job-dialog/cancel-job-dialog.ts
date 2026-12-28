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
import { Button, Dialog, DialogFooter, InlineMessage } from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type Job } from '../job';
import { JobsApi } from '../jobs-api';

/** Asks before a job is stopped. */
@Component({
  selector: 'app-cancel-job-dialog',
  templateUrl: './cancel-job-dialog.html',
  styleUrl: './cancel-job-dialog.scss',
  imports: [Button, Dialog, DialogFooter, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CancelJobDialog {
  private readonly api = inject(JobsApi);
  protected readonly connection = inject(HostConnection);

  /** The job to stop; null while nothing is asked. */
  readonly job = input.required<Job | null>();
  readonly closed = output<void>();
  /** The host took it; the job's state follows. */
  readonly asked = output<Job>();

  protected readonly busy = signal(false);
  /** Why it was not cancelled. */
  protected readonly failure = linkedSignal({
    source: () => this.job()?.id,
    computation: () => '',
  });

  protected async cancel(): Promise<void> {
    const job = this.job();
    if (!job || this.busy()) return;
    this.failure.set('');
    this.busy.set(true);
    try {
      await firstValueFrom(this.api.cancel(job.id));
      this.asked.emit(job);
    } catch (error) {
      const { status, error: answer } = error as HttpErrorResponse;
      // It ended meanwhile, which its state says.
      if (status === 409) this.asked.emit(job);
      else this.failure.set(answer?.detail ?? 'It is still running. Try again.');
    } finally {
      this.busy.set(false);
    }
  }
}
