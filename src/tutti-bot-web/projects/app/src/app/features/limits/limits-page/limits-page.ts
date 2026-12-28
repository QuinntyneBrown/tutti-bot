import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  signal,
} from '@angular/core';
import {
  Button,
  Card,
  Form,
  FormActions,
  InlineMessage,
  Skeleton,
  ToastService,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { BotSetup } from '../../../shared/bot-setup/bot-setup';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { FoldersApi } from '../folders-api';
import { ResearchTimes } from '../research-times/research-times';
import { ResearchTimesApi } from '../research-times-api';
import { WatchedFolders } from '../watched-folders/watched-folders';

/** When a bot works by itself. What is changed stays until it is saved or discarded. */
@Component({
  selector: 'app-limits-page',
  templateUrl: './limits-page.html',
  styleUrl: './limits-page.scss',
  imports: [
    BotSetup,
    Button,
    Card,
    Form,
    FormActions,
    InlineMessage,
    ResearchTimes,
    Skeleton,
    WatchedFolders,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LimitsPage {
  private readonly api = inject(ResearchTimesApi);
  private readonly foldersApi = inject(FoldersApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();

  protected readonly bot = inject(BotsApi).one(() => this.botId());
  protected readonly stored = this.api.of(() => this.botId());
  protected readonly storedFolders = this.foldersApi.of(() => this.botId());
  protected readonly botName = computed(() =>
    this.bot.hasValue() ? this.bot.value().name : 'The bot',
  );
  protected readonly times = linkedSignal<readonly string[]>(() =>
    this.stored.hasValue() ? this.stored.value().times : [],
  );
  protected readonly folders = linkedSignal<readonly string[]>(() =>
    this.storedFolders.hasValue() ? this.storedFolders.value().paths : [],
  );
  protected readonly saving = signal(false);
  protected readonly failed = signal(false);

  constructor() {
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
  }

  protected reload(): void {
    if (this.stored.error()) this.stored.reload();
    if (this.storedFolders.error()) this.storedFolders.reload();
  }

  protected discard(): void {
    this.failed.set(false);
    this.times.set(this.stored.hasValue() ? this.stored.value().times : []);
    this.folders.set(this.storedFolders.hasValue() ? this.storedFolders.value().paths : []);
  }

  protected async save(): Promise<void> {
    if (this.saving()) return;
    this.failed.set(false);
    this.saving.set(true);
    try {
      this.storedFolders.set(
        await firstValueFrom(this.foldersApi.save(this.botId(), this.folders())),
      );
      this.stored.set(await firstValueFrom(this.api.save(this.botId(), this.times())));
      this.toasts.show({ tone: 'success', title: 'Limits saved' });
    } catch {
      this.failed.set(true);
    } finally {
      this.saving.set(false);
    }
  }
}
