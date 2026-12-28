import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { HostConnection } from '../../../core/events/host-connection';
import { BotSetup } from '../../../shared/bot-setup/bot-setup';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { BotForm } from '../bot-form/bot-form';

@Component({
  selector: 'app-bot-profile-page',
  templateUrl: './bot-profile-page.html',
  styleUrl: './bot-profile-page.scss',
  imports: [BotForm, BotSetup],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotProfilePage {
  readonly botId = input.required<string>();

  protected readonly bot = inject(BotsApi).one(() => this.botId());

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.bot, () => connection.revision('bots'));
  }
}
