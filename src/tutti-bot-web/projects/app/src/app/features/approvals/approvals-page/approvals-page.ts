import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Button, Card, EmptyState, InlineMessage, Skeleton, SplitView } from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { ApprovalDetail } from '../approval-detail/approval-detail';
import { ApprovalList } from '../approval-list/approval-list';
import { ApprovalsApi } from '../approvals-api';

/** The actions that wait for the owner, and the whole of the chosen one. */
@Component({
  selector: 'app-approvals-page',
  templateUrl: './approvals-page.html',
  styleUrl: './approvals-page.scss',
  imports: [
    ApprovalDetail,
    ApprovalList,
    Button,
    Card,
    EmptyState,
    InlineMessage,
    RouterLink,
    Skeleton,
    SplitView,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApprovalsPage {
  private readonly router = inject(Router);

  /** The chosen request, from the address. */
  readonly id = input<string>();

  protected readonly approvals = inject(ApprovalsApi).pending();
  protected readonly chosen = computed(() => {
    const all = this.approvals.hasValue() ? this.approvals.value() : [];
    return all.find((approval) => approval.id === this.id()) ?? all.at(0);
  });
  protected readonly summary = computed(() => {
    if (!this.approvals.hasValue()) return 'Requests expire after 24 hours';
    const waiting = this.approvals.value().length;
    return waiting === 0
      ? 'Nothing is waiting for you'
      : `${waiting} waiting · requests expire after 24 hours`;
  });

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.approvals, () => connection.revision('approvals'));
  }

  protected choose(id: string): void {
    void this.router.navigate(['/approvals', id]);
  }
}
