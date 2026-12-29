import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {
  Alert,
  AlertActions,
  InlineStatus,
  Button,
  Card,
  EmptyState,
  Skeleton,
  ToastService,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotCreateDialog } from '../bot-create-dialog/bot-create-dialog';
import { type Bot } from '../bot';
import { BotsApi } from '../bots-api';

@Component({
  selector: 'app-bots-page',
  templateUrl: './bots-page.html',
  styleUrl: './bots-page.scss',
  imports: [
    Alert,
    AlertActions,
    InlineStatus,
    BotCreateDialog,
    Button,
    Card,
    EmptyState,
    RouterLink,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotsPage {
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  private readonly api = inject(BotsApi);
  protected readonly connection = inject(HostConnection);
  protected readonly bots = this.api.list();
  protected readonly state = loadState(this.bots);
  protected readonly creating = signal(false);
  protected readonly busyBotId = signal<string | null>(null);
  protected readonly summary = computed(() => {
    if (!this.bots.hasValue()) return '';
    const bots = this.bots.value();
    const paused = bots.filter((bot) => bot.status === 'Paused').length;
    return `${bots.length} ${bots.length === 1 ? 'bot' : 'bots'} · ${paused} paused`;
  });

  constructor() {
    reloadOnChange(this.bots, () => this.connection.revision('bots'));
  }

  protected created(bot: Bot): void {
    this.bots.reload();
    this.toasts.show({
      tone: 'success',
      title: `${bot.name} is ready`,
      text: 'Default policy and limits applied.',
      action: 'Add goals',
      onAction: () => void this.router.navigate(['/bots', bot.id, 'goals']),
    });
  }

  protected togglePause(bot: Bot): void {
    if (this.busyBotId() === bot.id) return;
    this.busyBotId.set(bot.id);
    const request = bot.status === 'Paused' ? this.api.resume(bot.id) : this.api.pause(bot.id);
    request.subscribe({
      next: () => {
        this.busyBotId.set(null);
        this.bots.reload();
      },
      error: () => {
        this.busyBotId.set(null);
        this.toasts.show({
          tone: 'danger',
          title: `Couldn’t update ${bot.name}`,
          text: 'Nothing was changed. Try again.',
        });
      },
    });
  }
}
