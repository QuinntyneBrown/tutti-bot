import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  input,
  signal,
  untracked,
} from '@angular/core';
import { Router } from '@angular/router';
import {
  Button,
  Card,
  EmptyState,
  InlineMessage,
  Skeleton,
  StatusTabs,
  ToastService,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { CancelJobDialog } from '../cancel-job-dialog/cancel-job-dialog';
import { type Job, hasEnded } from '../job';
import { JobDrawer } from '../job-drawer/job-drawer';
import { JobList } from '../job-list/job-list';
import { JobsApi } from '../jobs-api';

const HALF_MINUTE = 30_000;

/** The work the bots sent to Tutti, followed live. */
@Component({
  selector: 'app-jobs-page',
  templateUrl: './jobs-page.html',
  styleUrl: './jobs-page.scss',
  imports: [
    Button,
    CancelJobDialog,
    Card,
    EmptyState,
    InlineMessage,
    JobDrawer,
    JobList,
    Skeleton,
    StatusTabs,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class JobsPage {
  private readonly api = inject(JobsApi);

  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);

  /** The opened job, from the address. */
  readonly id = input<string>();

  protected readonly listing = this.api.list();
  protected readonly state = loadState(this.listing, ({ jobs }) => jobs.length === 0);
  protected readonly filter = signal('all');
  /** The job the owner is asked about before it is cancelled. */
  protected readonly asking = signal<Job | null>(null);
  /** Those that Tutti was asked to stop. */
  protected readonly cancelling = signal<ReadonlySet<string>>(new Set());
  /** Moves on so that running times do. */
  protected readonly now = signal(new Date());
  private readonly jobs = computed(() =>
    this.listing.hasValue() ? this.listing.value().jobs : [],
  );
  private readonly unfinished = computed(() => this.jobs().filter((job) => !hasEnded(job)));
  private readonly done = computed(() => this.jobs().filter(hasEnded));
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
    effect(() => {
      const cancelling = this.cancelling();
      const settled = this.done().filter(({ id }) => cancelling.has(id));
      if (settled.length > 0) untracked(() => this.settle(settled));
    });
    const clock = setInterval(() => this.now.set(new Date()), HALF_MINUTE);
    inject(DestroyRef).onDestroy(() => clearInterval(clock));
  }

  protected asked(job: Job): void {
    this.asking.set(null);
    this.cancelling.update((ids) => new Set(ids).add(job.id));
    this.listing.reload();
  }

  /** Says how the jobs that were to be cancelled ended. */
  private settle(jobs: readonly Job[]): void {
    const ids = new Set(jobs.map(({ id }) => id));
    this.cancelling.update((all) => new Set([...all].filter((id) => !ids.has(id))));
    for (const { status, sentAt } of jobs) {
      this.toasts.show(
        status !== 'Cancelled'
          ? { title: 'The job had already ended', text: 'Nothing was cancelled.' }
          : {
              title: 'Job cancelled',
              text: sentAt ? 'Tutti confirmed it stopped.' : 'It was never sent to Tutti.',
            },
      );
    }
  }

  protected open(id?: string): void {
    void this.router.navigate(id ? ['/jobs', id] : ['/jobs']);
  }
}
