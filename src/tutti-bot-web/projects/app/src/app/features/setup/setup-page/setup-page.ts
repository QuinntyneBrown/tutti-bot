import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Injector,
  afterNextRender,
  computed,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import {
  Alert,
  AppFrame,
  Button,
  Card,
  CenteredScreen,
  Progress,
  Skeleton,
  ThemeToggle,
  TopBar,
} from '@tutti/components';
import { loadState } from '../../../shared/load-state';
import { type Bot } from '../../bots/bot';
import { ConnectStep } from '../connect-step/connect-step';
import { DataStep } from '../data-step/data-step';
import { DoneStep } from '../done-step/done-step';
import { FirstBotStep } from '../first-bot-step/first-bot-step';
import { ProfilesStep } from '../profiles-step/profiles-step';
import { SetupApi } from '../setup-api';

const STEPS = ['Connect Tutti', 'Agent profiles', 'Your data', 'First bot'] as const;

/** First-run setup, one step at a time. */
@Component({
  selector: 'app-setup-page',
  templateUrl: './setup-page.html',
  styleUrl: './setup-page.scss',
  imports: [
    Alert,
    AppFrame,
    Button,
    Card,
    CenteredScreen,
    ConnectStep,
    DataStep,
    DoneStep,
    FirstBotStep,
    ProfilesStep,
    Progress,
    Skeleton,
    ThemeToggle,
    TopBar,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SetupPage {
  private readonly injector = inject(Injector);
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');

  protected readonly engine = inject(SetupApi).engine();
  protected readonly state = loadState(this.engine);
  protected readonly steps = STEPS;
  /** How many steps are done. */
  protected readonly done = signal(0);
  protected readonly place = computed(() => {
    const step = Math.min(this.done(), STEPS.length - 1);
    return `Step ${step + 1} of ${STEPS.length} · ${STEPS[step]}`;
  });

  /** The bot that setup made last. */
  protected readonly bot = signal<Bot | null>(null);

  protected next(): void {
    this.done.update((done) => done + 1);
    this.focusStep();
  }

  protected finish(bot: Bot): void {
    this.bot.set(bot);
    this.done.set(STEPS.length);
    this.focusStep();
  }

  /** The control that had the focus is gone with its step. */
  private focusStep(): void {
    afterNextRender(() => this.heading().nativeElement.focus(), { injector: this.injector });
  }
}
