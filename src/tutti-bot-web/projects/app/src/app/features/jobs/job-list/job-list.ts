import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { Card, KindTag, List, SelectableRow, StatusLabel } from '@tutti/components';
import { duration } from '../../../shared/duration';
import { type Job } from '../job';
import { jobState } from '../job-state';

/** The jobs with their state. Choosing one opens it. */
@Component({
  selector: 'app-job-list',
  templateUrl: './job-list.html',
  styleUrl: './job-list.scss',
  imports: [Card, KindTag, List, SelectableRow, StatusLabel],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class JobList {
  readonly jobs = input.required<readonly Job[]>();
  readonly now = input.required<Date>();
  readonly choose = output<string>();

  protected readonly rows = computed(() =>
    this.jobs().map((job) => ({
      ...job,
      meta: `${job.bot} · ${jobState(job, this.now())}`,
      time: job.runMs !== null ? duration(job.runMs) : clock(job.sentAt),
    })),
  );
}

const clock = (at: string | null) =>
  at ? new Date(at).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' }) : undefined;
