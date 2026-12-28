import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { ApprovalCard, DescriptionList, Fact, InlineMessage } from '@tutti/components';
import { when } from '../../../shared/when';
import { type Approval } from '../approval';
import { titleOf } from '../approval-words';
import { contentFacts } from '../content-facts';

/** One request with its bot, reason, expiry and whole exact content (L2-042). */
@Component({
  selector: 'app-approval-detail',
  templateUrl: './approval-detail.html',
  styleUrl: './approval-detail.scss',
  imports: [ApprovalCard, DescriptionList, Fact, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApprovalDetail {
  readonly approval = input.required<Approval>();

  protected readonly title = computed(() => titleOf(this.approval()));
  protected readonly expires = computed(() => when(new Date(this.approval().expiresAt)));
  protected readonly content = computed(() => contentFacts(this.approval()));
}
