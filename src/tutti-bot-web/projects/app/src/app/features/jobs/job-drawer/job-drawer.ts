import { type HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import {
  Button,
  CodeBlock,
  DescriptionList,
  Drawer,
  DrawerEyebrow,
  DrawerSection,
  Fact,
  InlineMessage,
  KindTag,
  Skeleton,
  StatusLabel,
  StatusTrack,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { when } from '../../../shared/when';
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
  readonly closed = output<void>();

  protected readonly resource = inject(JobsApi).one(() => this.id());
  protected readonly detail = computed(() =>
    this.resource.hasValue() ? this.resource.value() : undefined,
  );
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
    const connection = inject(HostConnection);
    reloadOnChange(this.resource, () => connection.revision('work'));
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
