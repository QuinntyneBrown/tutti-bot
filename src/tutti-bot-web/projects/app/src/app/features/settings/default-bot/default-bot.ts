import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  linkedSignal,
  signal,
} from '@angular/core';
import {
  Button,
  Card,
  FormField,
  InlineMessage,
  Select,
  Skeleton,
  ToastService,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { SettingsApi } from '../settings-api';

/** The owner chooses which bot answers a message that names none. */
@Component({
  selector: 'app-default-bot',
  templateUrl: './default-bot.html',
  styleUrl: './default-bot.scss',
  imports: [Button, Card, FormField, InlineMessage, Select, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DefaultBot {
  private readonly api = inject(SettingsApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);
  protected readonly bots = inject(BotsApi).list();
  protected readonly saved = this.api.defaultBot();
  protected readonly state = loadState(this.saved);

  protected readonly options = computed(() =>
    (this.bots.hasValue() ? this.bots.value() : []).map(({ id, name }) => ({
      value: id,
      label: name,
    })),
  );
  private readonly savedId = computed(() =>
    this.saved.hasValue() ? (this.saved.value().botId ?? '') : '',
  );
  protected readonly chosen = linkedSignal(() => this.savedId());
  protected readonly saving = signal(false);
  protected readonly failed = signal(false);

  constructor() {
    for (const read of [this.bots, this.saved]) {
      reloadOnChange(read, () => this.connection.revision('bots'));
    }
  }

  protected reload(): void {
    this.bots.reload();
    this.saved.reload();
  }

  protected save(event: Event): void {
    event.preventDefault();
    if (this.saving()) return;
    this.failed.set(false);
    this.saving.set(true);
    this.api.saveDefaultBot(this.chosen()).subscribe({
      next: () => {
        this.saving.set(false);
        this.toasts.show({ tone: 'success', title: 'Settings saved' });
      },
      error: () => {
        this.saving.set(false);
        this.failed.set(true);
      },
    });
  }
}
