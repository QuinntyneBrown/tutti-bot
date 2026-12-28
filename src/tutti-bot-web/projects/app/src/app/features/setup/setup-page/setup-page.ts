import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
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
import { ConnectStep } from '../connect-step/connect-step';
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
    Progress,
    Skeleton,
    ThemeToggle,
    TopBar,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SetupPage {
  private readonly router = inject(Router);

  protected readonly engine = inject(SetupApi).engine();
  protected readonly state = loadState(this.engine);
  protected readonly steps = STEPS;
  /** How many steps are done. */
  protected readonly done = signal(0);
  protected readonly place = computed(
    () => `Step ${this.done() + 1} of ${STEPS.length} · ${STEPS[this.done()]}`,
  );

  protected next(): void {
    void this.router.navigateByUrl('/bots');
  }
}
