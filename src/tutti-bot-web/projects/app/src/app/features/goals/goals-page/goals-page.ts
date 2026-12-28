import { formatDate } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  LOCALE_ID,
  computed,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import {
  Banner,
  Button,
  Card,
  EmptyState,
  InlineMessage,
  InlineStatus,
  List,
  ListItem,
  Skeleton,
  ToastService,
  type InlineStatusTone,
} from '@tutti/components';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { BotSetup } from '../../../shared/bot-setup/bot-setup';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { when } from '../../../shared/when';
import { BotsApi } from '../../bots/bots-api';
import { DeleteGoalDialog } from '../delete-goal-dialog/delete-goal-dialog';
import { type Goal } from '../goal';
import { GoalDialog } from '../goal-dialog/goal-dialog';
import { type GoalStatus } from '../goal-fields';
import { GoalsApi } from '../goals-api';

const TONES: Readonly<Record<GoalStatus, InlineStatusTone>> = {
  Active: 'success',
  Paused: 'warning',
  Done: 'neutral',
};

@Component({
  selector: 'app-goals-page',
  templateUrl: './goals-page.html',
  styleUrl: './goals-page.scss',
  imports: [
    Banner,
    BotSetup,
    Button,
    Card,
    DeleteGoalDialog,
    EmptyState,
    GoalDialog,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GoalsPage {
  private readonly api = inject(GoalsApi);
  private readonly list = viewChild<unknown, ElementRef<HTMLElement>>('list', { read: ElementRef });
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  private readonly locale = inject(LOCALE_ID);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();

  protected readonly bot = inject(BotsApi).one(() => this.botId());
  protected readonly goals = this.api.list(() => this.botId());
  protected readonly state = loadState(this.goals);
  protected readonly editing = signal(false);
  protected readonly chosen = signal<Goal | null>(null);
  protected readonly deleting = signal<Goal | null>(null);
  /** The goal whose confirmation is on its way. */
  protected readonly confirming = signal<string | null>(null);
  protected readonly refused = signal(false);
  protected readonly tones = TONES;
  protected readonly summary = computed(() => {
    const goals = this.goals.hasValue() ? this.goals.value() : [];
    if (goals.length === 0) return '';
    const count = (status: GoalStatus) => goals.filter((goal) => goal.status === status).length;
    const active = count('Active');
    return `${active} active ${active === 1 ? 'goal' : 'goals'} · ${count('Paused')} paused · ${count('Done')} done`;
  });

  constructor() {
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
    reloadOnChange(this.goals, () => this.connection.revision('bots'));
    reloadOnChange(this.goals, () => this.connection.revision('approvals'));
  }

  /** The bot's newest note stands for the description, which the dialog still shows. */
  protected meta({ description, followUpOn, lastNote, unconfirmed }: Goal): string {
    if (unconfirmed) return 'From outside · unconfirmed';
    if (lastNote) return `Note added ${when(new Date(lastNote.at))}: ${lastNote.text}`;
    const followUp = followUpOn
      ? `follow up ${formatDate(followUpOn, 'd MMM y', this.locale)}`
      : '';
    return [description, followUp].filter(Boolean).join(' · ');
  }

  protected review(request: string): void {
    void this.router.navigate(['/approvals', request]);
  }

  protected async confirm(goal: Goal): Promise<void> {
    if (this.confirming()) return;
    this.confirming.set(goal.id);
    this.refused.set(false);
    try {
      await firstValueFrom(this.api.confirm(this.botId(), goal.id));
      // The button goes away with the warning.
      this.list()?.nativeElement.focus();
      this.changed('Goal confirmed');
    } catch {
      this.refused.set(true);
    } finally {
      this.confirming.set(null);
    }
  }

  protected edit(goal: Goal | null): void {
    this.chosen.set(goal);
    this.editing.set(true);
  }

  protected changed(title: string): void {
    this.goals.reload();
    this.toasts.show({ tone: 'success', title });
  }
}
