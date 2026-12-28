import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Badge, Button, Icon } from '@tutti/components';

/** The number of waiting requests, as a link to them. */
@Component({
  selector: 'app-approval-badge',
  templateUrl: './approval-badge.html',
  styleUrl: './approval-badge.scss',
  imports: [Badge, Button, Icon, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApprovalBadge {
  readonly waiting = input.required<number>();

  protected readonly label = computed(
    () => `${this.waiting()} ${this.waiting() === 1 ? 'approval' : 'approvals'} waiting`,
  );
}
