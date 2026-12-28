import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  input,
  output,
  signal,
} from '@angular/core';
import {
  ApprovalCard,
  DescriptionList,
  Fact,
  InlineMessage,
  type ApprovalAnswer,
} from '@tutti/components';
import { when } from '../../../shared/when';
import { type Approval } from '../approval';
import { type ApprovalNotice } from '../approval-notice';
import { approveLabelOf } from '../approval-words';
import { contentFacts } from '../content-facts';

/**
 * Another request can take the place of the one just answered, under the same pointer. It takes no
 * answer for this long, so that a double click never decides content the owner has not seen.
 */
const UNSEEN_MS = 700;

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
  readonly notice = input<ApprovalNotice | null>(null);
  readonly answering = input<ApprovalAnswer | null>(null);
  readonly reachable = input(true);
  readonly approve = output();
  readonly decline = output();
  readonly tryAgain = output();

  protected readonly seen = signal(false);

  protected readonly title = computed(() => this.approval().title);
  protected readonly expired = computed(() => this.approval().state === 'Expired');
  protected readonly tried = computed(() => {
    const { unclearAt } = this.approval();
    return unclearAt && when(new Date(unclearAt));
  });
  protected readonly actions = computed(() => {
    if (this.tried()) return 'retry';
    return this.expired() ? 'none' : 'decide';
  });
  protected readonly expires = computed(() => when(new Date(this.approval().expiresAt)));
  protected readonly content = computed(() => contentFacts(this.approval()));
  protected readonly approveLabel = computed(() => approveLabelOf(this.approval()));
  private readonly id = computed(() => this.approval().id);

  constructor() {
    effect((onCleanup) => {
      this.id();
      this.seen.set(false);
      const timer = setTimeout(() => this.seen.set(true), UNSEEN_MS);
      onCleanup(() => clearTimeout(timer));
    });
  }
}
