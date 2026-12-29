import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Button, Card, ToastService } from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { BotSetup } from '../../../shared/bot-setup/bot-setup';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { BotDeleteDialog } from '../bot-delete-dialog/bot-delete-dialog';
import { BotForm } from '../bot-form/bot-form';

@Component({
  selector: 'app-bot-profile-page',
  templateUrl: './bot-profile-page.html',
  styleUrl: './bot-profile-page.scss',
  imports: [BotDeleteDialog, BotForm, BotSetup, Button, Card],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotProfilePage {
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();

  protected readonly bot = inject(BotsApi).one(() => this.botId());
  protected readonly deleting = signal(false);

  constructor() {
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
  }

  protected deleted(): void {
    const name = this.bot.hasValue() ? this.bot.value().name : 'Bot';
    this.toasts.show({
      tone: 'success',
      title: `${name} was deleted`,
      text: 'Shared records and redacted action log entries remain.',
    });
    void this.router.navigate(['/bots']);
  }
}
