import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {
  Button,
  Card,
  EmptyState,
  InlineMessage,
  Skeleton,
  SplitView,
  ToastService,
  type ApprovalAnswer,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { PolicyApi } from '../../policy/policy-api';
import { type Approval } from '../approval';
import { ApprovalDetail } from '../approval-detail/approval-detail';
import { ApprovalList } from '../approval-list/approval-list';
import { type ApprovalNotice } from '../approval-notice';
import { ApprovalsApi } from '../approvals-api';
import { contentFacts } from '../content-facts';
import { SendAgainDialog } from '../send-again-dialog/send-again-dialog';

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
    SendAgainDialog,
    Skeleton,
    SplitView,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApprovalsPage {
  private readonly router = inject(Router);
  private readonly api = inject(ApprovalsApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  /** The chosen request, from the address. */
  readonly id = input<string>();

  protected readonly approvals = this.api.list();
  private readonly lifetime = inject(PolicyApi).lifetime();
  protected readonly state = loadState(this.approvals);
  protected readonly answering = signal<ApprovalAnswer | null>(null);
  protected readonly notice = signal<ApprovalNotice | null>(null);
  /** The one the owner is asked about before it is requested again. */
  protected readonly unclear = signal<Approval | null>(null);
  private readonly region = viewChild<ElementRef<HTMLElement>>('region');
  protected readonly chosen = computed(() => {
    const all = this.approvals.hasValue() ? this.approvals.value() : [];
    return all.find((approval) => approval.id === this.id()) ?? all.at(0);
  });
  protected readonly summary = computed(() => {
    const { hours } = this.lifetime.hasValue() ? this.lifetime.value() : { hours: null };
    const expiry = hours && `requests expire after ${hours === 1 ? '1 hour' : `${hours} hours`}`;
    if (!this.approvals.hasValue()) return expiry ? expiry[0].toUpperCase() + expiry.slice(1) : '';
    const waiting = this.approvals.value().filter(({ state }) => state === 'Pending').length;
    if (waiting === 0) return 'Nothing is waiting for you';
    return `${waiting} waiting` + (expiry ? ` · ${expiry}` : '');
  });

  constructor() {
    reloadOnChange(this.approvals, () => this.connection.revision('approvals'));
  }

  protected choose(id: string): void {
    void this.router.navigate(['/approvals', id]);
  }

  protected answer(approval: Approval, answer: ApprovalAnswer): void {
    if (this.answering()) return;
    this.answering.set(answer);
    this.notice.set(null);
    this.api[answer](approval).subscribe({
      next: () => this.answered(approval, answer),
      error: (error: HttpErrorResponse) => {
        const now =
          error.status === 409 ? (error.error?.request as Approval | undefined) : undefined;
        if (now) this.moved(approval, now);
        else this.failed(approval);
      },
    });
  }

  /** The new request takes the place of the one that failed and needs its own answer. */
  protected asked(request: Approval): void {
    const old = this.unclear();
    this.unclear.set(null);
    if (!old) return;
    this.replace(old, request);
    void this.router.navigate(['/approvals', request.id]);
  }

  private answered(approval: Approval, answer: ApprovalAnswer): void {
    this.replace(approval);
    this.toasts.show(
      answer === 'approve'
        ? {
            tone: 'success',
            title: 'Approved',
            text: `${approval.bot} is carrying it out on this computer.`,
            action: 'See the action log',
            onAction: () => void this.router.navigate(['/log']),
          }
        : { title: 'Declined', text: 'Nothing was done.' },
    );
  }

  /** Nothing ran: the request was closed, or its content changed and a new request takes its place. */
  private moved(old: Approval, now: Approval): void {
    if (now.state !== 'Pending') {
      const expired = now.state === 'Expired';
      this.replace(old, expired ? now : undefined);
      this.toasts.show({
        title: 'Nothing was done',
        text: expired ? 'This request expired.' : 'This request was already closed.',
      });
      return;
    }
    this.notice.set({
      approvalId: now.id,
      tone: 'warning',
      lead: 'Nothing was done.',
      text: `${changed(old, now)} changed while you were reading. Check this new request.`,
    });
    this.replace(old, now);
    void this.router.navigate(['/approvals', now.id]);
  }

  private failed(approval: Approval): void {
    this.answering.set(null);
    this.notice.set({
      approvalId: approval.id,
      tone: 'danger',
      lead: 'Your answer wasn’t saved.',
      text: 'The request is still waiting. Try again.',
    });
  }

  private replace(old: Approval, now?: Approval): void {
    this.answering.set(null);
    this.approvals.update((all) =>
      (all ?? []).flatMap((approval) => (approval.id !== old.id ? approval : (now ?? []))),
    );
    // The button that had the focus is gone or belongs to another request.
    this.region()?.nativeElement.focus();
  }
}

/** The names of the values that differ, such as "Price and body". */
function changed(old: Approval, now: Approval): string {
  const before = new Map(contentFacts(old).map((fact) => [fact.term, fact.text]));
  const after = new Map(contentFacts(now).map((fact) => [fact.term, fact.text]));
  const terms = [...new Set([...before.keys(), ...after.keys()])]
    .filter((term) => before.get(term) !== after.get(term))
    .map((term, index) => (index === 0 ? term : term.toLowerCase()));
  return terms.length === 0 ? 'The content' : new Intl.ListFormat('en-GB').format(terms);
}
