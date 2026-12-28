import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { Select } from '@tutti/components';
import { HostConnection } from '../../core/events/host-connection';
import { BotsApi } from '../../features/bots/bots-api';
import { reloadOnChange } from '../reload-on-change';

/** Moves a screen of one bot to the same screen of another. */
@Component({
  selector: 'app-bot-picker',
  templateUrl: './bot-picker.html',
  styleUrl: './bot-picker.scss',
  imports: [Select],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotPicker {
  private readonly router = inject(Router);

  readonly botId = input.required<string>();
  /** The last part of the screen's address. */
  readonly section = input.required<string>();

  private readonly bots = inject(BotsApi).list();
  protected readonly options = computed(() =>
    (this.bots.hasValue() ? this.bots.value() : []).map(({ id, name }) => ({
      value: id,
      label: name,
    })),
  );

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.bots, () => connection.revision('bots'));
  }

  protected choose(botId: string): void {
    void this.router.navigate(['/bots', botId, this.section()]);
  }
}
