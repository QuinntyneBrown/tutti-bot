import { httpResource } from '@angular/common/http';
import { Injectable, computed, effect, inject, linkedSignal, untracked } from '@angular/core';
import { Router } from '@angular/router';
import { ToastService } from '@tutti/components';
import { HostConnection } from '../core/events/host-connection';
import { titleOf } from '../features/approvals/approval-words';
import { reloadOnChange } from '../shared/reload-on-change';
import { type ApprovalCount } from './approval-count';

/** The number of waiting requests for every screen. A new request is announced without moving the focus. */
@Injectable()
export class WaitingApprovals {
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  private readonly count = httpResource<ApprovalCount>(() => '/api/approvals/count');
  /** The last count that was read: it stays while the host does not answer. */
  private readonly last = linkedSignal<ApprovalCount | undefined, ApprovalCount | undefined>({
    source: () => (this.count.hasValue() ? this.count.value() : undefined),
    computation: (now, before) => now ?? before?.value,
  });
  private announcedUntil: number | null = null;

  readonly waiting = computed(() => this.last()?.waiting ?? 0);

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.count, () => connection.revision('approvals'));
    effect(() => {
      const count = this.last();
      if (count) untracked(() => this.announce(count));
    });
  }

  /** Requests all live equally long, so a newer one expires later than any seen before. */
  private announce({ newest }: ApprovalCount): void {
    const before = this.announcedUntil;
    const until = newest ? Date.parse(newest.expiresAt) : 0;
    this.announcedUntil = Math.max(before ?? 0, until);
    // The first count is not news, and the Approvals screen shows a new request itself.
    if (before === null || !newest || until <= before || this.router.url.startsWith('/approvals')) {
      return;
    }
    this.toasts.show({
      title: `${newest.bot} needs your approval`,
      text: titleOf(newest),
      action: 'Review',
      onAction: () => void this.router.navigate(['/approvals', newest.id]),
    });
  }
}
