import { type HttpErrorResponse, type HttpResourceRef } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {
  Button,
  Card,
  EmptyState,
  InlineMessage,
  Skeleton,
  Tabs,
  type Tab,
} from '@tutti/components';
import { type Bot } from '../../features/bots/bot';

const TABS: readonly Tab[] = [
  { id: 'profile', label: 'Profile' },
  { id: 'goals', label: 'Goals' },
  { id: 'limits', label: 'Schedule and limits' },
];

/** The frame of the screens that set up one bot: its name, a tab for each, and what shows until it is read. */
@Component({
  selector: 'app-bot-setup',
  templateUrl: './bot-setup.html',
  styleUrl: './bot-setup.scss',
  imports: [Button, Card, EmptyState, InlineMessage, RouterLink, Skeleton, Tabs],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotSetup {
  private readonly router = inject(Router);

  readonly botId = input.required<string>();
  readonly bot = input.required<HttpResourceRef<Bot | undefined>>();
  readonly current = input.required<string>();
  readonly subtitle = input('');

  protected readonly tabs = TABS;
  protected readonly state = computed(() => {
    const error = this.bot().error() as HttpErrorResponse | undefined;
    if (error) return error.status === 404 ? 'missing' : 'failed';
    return this.bot().hasValue() ? 'content' : 'loading';
  });

  protected open(tab: string): void {
    if (tab !== this.current()) void this.router.navigate(['/bots', this.botId(), tab]);
  }
}
