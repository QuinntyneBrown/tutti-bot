import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Button } from '../button/button';
import { KindTag } from '../kind-tag/kind-tag';
import { ApprovalActions } from './approval-actions';
import { ApprovalAnswer } from './approval-answer';

let nextId = 0;

/**
 * A request that waits for the owner's answer (design system "Approval card"), on a `<section>`.
 * The exact content to be approved is projected, normally a `dl[tutti-description-list]`; a
 * `tutti-inline-message` (content changed, expired, failed) is placed above it. While an answer
 * is saved both buttons are disabled and the chosen one is busy.
 */
@Component({
  selector: 'section[tutti-approval-card]',
  templateUrl: './approval-card.html',
  styleUrl: './approval-card.scss',
  imports: [Button, KindTag],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'card approval-card',
    '[attr.aria-labelledby]': 'titleId',
    '[attr.aria-busy]': 'answering() ? "true" : null',
  },
})
export class ApprovalCard {
  readonly heading = input.required<string>();
  readonly headingLevel = input<2 | 3>(2);
  /** The action's type, such as "email.send". */
  readonly kind = input.required<string>();
  readonly actions = input<ApprovalActions>('decide');
  readonly answering = input<ApprovalAnswer | null>(null);
  /** No answer can be given now, such as while the host does not answer. */
  readonly disabled = input(false);
  readonly approveLabel = input('Approve and send');
  readonly approvingLabel = input('Approving…');
  readonly declineLabel = input('Decline');
  readonly decliningLabel = input('Declining…');
  readonly retryLabel = input('Try again…');

  readonly approve = output<void>();
  readonly decline = output<void>();
  readonly retry = output<void>();

  protected readonly titleId = `tutti-approval-card-${nextId++}`;
}
