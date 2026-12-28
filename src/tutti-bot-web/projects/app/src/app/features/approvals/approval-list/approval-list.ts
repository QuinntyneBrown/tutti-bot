import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { Badge, Card, KindTag, List, SelectableRow } from '@tutti/components';
import { when } from '../../../shared/when';
import { type Approval } from '../approval';

/** The waiting requests, then those with an unclear outcome and those that expired lately. Choosing one shows it in full beside the list. */
@Component({
  selector: 'app-approval-list',
  templateUrl: './approval-list.html',
  styleUrl: './approval-list.scss',
  imports: [Badge, Card, KindTag, List, SelectableRow],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApprovalList {
  readonly approvals = input.required<readonly Approval[]>();
  readonly chosen = input<string>();
  readonly choose = output<string>();

  protected readonly rows = computed(() =>
    this.approvals().map((approval) => ({
      id: approval.id,
      kind: approval.kind,
      title: approval.title,
      expired: approval.state === 'Expired',
      meta: `${approval.bot} · ${time(approval)}`,
    })),
  );
}

function time({ state, expiresAt, unclearAt }: Approval): string {
  if (unclearAt) return `outcome unclear, tried ${when(new Date(unclearAt))}`;
  return `${state === 'Expired' ? 'expired' : 'Expires'} ${when(new Date(expiresAt))}`;
}
