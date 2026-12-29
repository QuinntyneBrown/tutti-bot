import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  effect,
  inject,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import {
  Button,
  CodeBlock,
  DescriptionList,
  Drawer,
  DrawerEyebrow,
  DrawerFooter,
  DrawerSection,
  Fact,
  InlineMessage,
  KindTag,
  Skeleton,
  StatusLabel,
  StatusTrack,
  ToastService,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { when } from '../../../shared/when';
import { type Job, hasEnded } from '../job';
import { type JobDetail } from '../job-detail';
import { jobState } from '../job-state';
import { JobsApi } from '../jobs-api';

/** One job in full: where it came from, why it waits and what came of it. Its output is shown as text only. */
@Component({
  selector: 'app-job-drawer',
  templateUrl: './job-drawer.html',
  styleUrl: './job-drawer.scss',
  imports: [
    Button,
    CodeBlock,
    DescriptionList,
    Drawer,
    DrawerEyebrow,
    DrawerFooter,
    DrawerSection,
    Fact,
    InlineMessage,
    KindTag,
    Skeleton,
    StatusLabel,
    StatusTrack,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class JobDrawer {
  /** The job to show; without one the drawer is closed. */
  readonly id = input<string>();
  readonly now = input.required<Date>();
  /** The owner asked to cancel it, and Tutti has not said yet that it stopped. */
  readonly cancelling = input(false);
  readonly closed = output<void>();
  /** Asks to cancel the job. */
  readonly cancel = output<Job>();

  private readonly jobsApi = inject(JobsApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);
  protected readonly deciding = signal(false);
  private readonly cancelButton = viewChild<unknown, ElementRef<HTMLElement>>('cancelButton', {
    read: ElementRef,
  });
  private readonly list = viewChild<unknown, ElementRef<HTMLElement>>('list', { read: ElementRef });

  protected readonly resource = this.jobsApi.one(() => this.id());
  protected readonly detail = computed(() =>
    this.resource.hasValue() ? this.resource.value() : undefined,
  );
  protected readonly unfinished = computed(() => {
    const job = this.detail()?.job;
    return job && !hasEnded(job) ? job : undefined;
  });
  protected readonly missing = computed(
    () => (this.resource.error() as HttpErrorResponse | undefined)?.status === 404,
  );
  protected readonly heading = computed(
    () => this.detail()?.job.title ?? (this.missing() ? 'There’s no job here' : 'Job'),
  );
  protected readonly facts = computed(() => {
    const detail = this.detail();
    return detail ? factsOf(detail, this.now()) : [];
  });
  protected readonly failure = computed(() => {
    const detail = this.detail();
    if (detail?.job.status !== 'Failed') return null;
    const reason = (detail.job.detail ?? 'Its answer could not be used').replace(/\.?$/, '.');
    if (!detail.retried) return reason;
    const effect = detail.job.kind === 'think' ? ', so no action ran' : '';
    return `${reason} It was retried once and failed again${effect}.`;
  });

  constructor() {
    reloadOnChange(this.resource, () => this.connection.revision('work'));
    effect(() => {
      const button = this.cancelButton()?.nativeElement;
      // The button goes away with the end of the job, and the focus must not.
      if (!this.unfinished() && button && button === document.activeElement) {
        this.list()?.nativeElement.focus();
      }
    });
  }

  protected ask(job: Job): void {
    if (!this.cancelling()) this.cancel.emit(job);
  }

  protected resend(): void {
    const id = this.id();
    if (!id || this.deciding()) return;
    this.deciding.set(true);
    this.jobsApi.resend(id).subscribe({
      next: () => {
        this.deciding.set(false);
        this.toasts.show({ tone: 'success', title: 'Queued a new request', text: 'The old uncertain send was cancelled.' });
        this.closed.emit();
      },
      error: () => {
        this.deciding.set(false);
        this.toasts.show({ tone: 'danger', title: 'Couldn’t resend', text: 'Nothing was changed. Try again.' });
      },
    });
  }

  protected abandon(): void {
    const id = this.id();
    if (!id || this.deciding()) return;
    this.deciding.set(true);
    this.jobsApi.abandon(id).subscribe({
      next: () => {
        this.deciding.set(false);
        this.toasts.show({ title: 'Cancelled without sending', text: 'No new job was queued.' });
        this.closed.emit();
      },
      error: () => {
        this.deciding.set(false);
        this.toasts.show({ tone: 'danger', title: 'Couldn’t cancel', text: 'Nothing was changed. Try again.' });
      },
    });
  }
}

function factsOf(detail: JobDetail, now: Date) {
  const { job, timeLimitSeconds: limit } = detail;
  return [
    { term: 'Bot', text: job.bot },
    { term: 'Started from', text: origin(detail, now) },
    { term: 'Job ID', text: detail.tuttiId ?? 'Tutti doesn’t have it yet', mono: !!detail.tuttiId },
    ...(limit === null
      ? []
      : [
          { term: 'Time limit', text: limit === 60 ? '1 minute' : `${limit / 60} minutes` },
          {
            term: 'Stays on',
            text: detail.localOnly ? 'This computer only' : 'Any computer in the factory',
          },
        ]),
    { term: 'Status', text: jobState(job, now) },
  ];
}

function origin({ job, origin, wokenAt }: JobDetail, now: Date): string {
  const time = wokenAt ? `, ${when(new Date(wokenAt), now)}` : '';
  switch (origin) {
    case 'Message':
      return `Chat with ${job.bot}${time}`;
    case 'Event':
      return `Something that changed${time}`;
    case 'Timer':
      return `A regular check${time}`;
    case 'Research':
      return `A research time${time}`;
    case null:
      return `Memories of the chat with ${job.bot}`;
  }
}
