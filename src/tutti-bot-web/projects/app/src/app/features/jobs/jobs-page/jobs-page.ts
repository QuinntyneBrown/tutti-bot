import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  inject,
  input,
  signal,
} from '@angular/core';
import { Router } from '@angular/router';
import { Button, Card, EmptyState, InlineMessage, Skeleton, StatusTabs } from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { type Job } from '../job';
import { JobDrawer } from '../job-drawer/job-drawer';
import { JobList } from '../job-list/job-list';
import { JobsApi } from '../jobs-api';

const HALF_MINUTE = 30_000;

/** The work the bots sent to Tutti, followed live. */
@Component({
  selector: 'app-jobs-page',
  templateUrl: './jobs-page.html',
  styleUrl: './jobs-page.scss',
  imports: [Button, Card, EmptyState, InlineMessage, JobDrawer, JobList, Skeleton, StatusTabs],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class JobsPage {
  private readonly api = inject(JobsApi);

  private readonly router = inject(Router);

  /** The opened job, from the address. */
  readonly id = input<string>();

  protected readonly listing = this.api.list();
  protected readonly state = loadState(this.listing, ({ jobs }) => jobs.length === 0);
  protected readonly filter = signal('all');
  /** Moves on so that running times do. */
  protected readonly now = signal(new Date());
  private readonly jobs = computed(() =>
    this.listing.hasValue() ? this.listing.value().jobs : [],
  );
  private readonly unfinished = computed(() => this.jobs().filter((job) => !ended(job)));
  private readonly done = computed(() => this.jobs().filter(ended));
  protected readonly tabs = computed(() => [
    { id: 'all', label: 'All' },
    { id: 'unfinished', label: 'Unfinished', count: this.unfinished().length },
    { id: 'done', label: 'Done', count: this.done().length },
  ]);
  protected readonly shown = computed(() => {
    const filter = this.filter();
    return filter === 'all' ? this.jobs() : filter === 'done' ? this.done() : this.unfinished();
  });

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.listing, () => connection.revision('work') + connection.revision('health'));
    const clock = setInterval(() => this.now.set(new Date()), HALF_MINUTE);
    inject(DestroyRef).onDestroy(() => clearInterval(clock));
  }

  protected open(id?: string): void {
    void this.router.navigate(id ? ['/jobs', id] : ['/jobs']);
  }
}

const ended = (job: Job) => !['Blocked', 'Queued', 'Running'].includes(job.status);
