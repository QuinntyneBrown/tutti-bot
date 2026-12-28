import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { Card, KindTag, List, SelectableRow } from '@tutti/components';
import { when } from '../../../shared/when';
import { type Approval } from '../approval';
import { titleOf } from '../approval-words';

/** The waiting requests. Choosing one shows it in full beside the list. */
@Component({
  selector: 'app-approval-list',
  templateUrl: './approval-list.html',
  styleUrl: './approval-list.scss',
  imports: [Card, KindTag, List, SelectableRow],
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
      title: titleOf(approval),
      meta: `${approval.bot} · Expires ${when(new Date(approval.expiresAt))}`,
    })),
  );
}
