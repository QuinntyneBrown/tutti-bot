import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  signal,
} from '@angular/core';
import { type HttpErrorResponse } from '@angular/common/http';
import { form, submit } from '@angular/forms/signals';
import {
  Banner,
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
import { refusedFields } from '../../../shared/refused-fields';
import { BotSetup } from '../../../shared/bot-setup/bot-setup';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { BotsApi } from '../../bots/bots-api';
import { FoldersApi } from '../folders-api';
import { LimitsApi } from '../limits-api';
import { LimitsForm } from '../limits-form/limits-form';
import { ResearchTimes } from '../research-times/research-times';
import { type LimitsFields } from '../limits-fields';
import { ResearchTimesApi } from '../research-times-api';
import { WatchedFolders } from '../watched-folders/watched-folders';

const EMPTY: LimitsFields = {
  stepsPerWakeUp: null,
  dailyCalls: null,
  heartbeatMinutes: null,
  runningStallMinutes: null,
  queuedStallMinutes: null,
};

/** When and how much a bot works by itself. What is changed stays until it is saved or discarded. */
@Component({
  selector: 'app-limits-page',
  templateUrl: './limits-page.html',
  styleUrl: './limits-page.scss',
  imports: [
    Banner,
    BotSetup,
    Button,
    Card,
    Form,
    FormActions,
    InlineMessage,
    LimitsForm,
    ResearchTimes,
    Skeleton,
    WatchedFolders,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LimitsPage {
  private readonly api = inject(ResearchTimesApi);
  private readonly limitsApi = inject(LimitsApi);
  private readonly foldersApi = inject(FoldersApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();

  protected readonly bot = inject(BotsApi).one(() => this.botId());
  protected readonly limits = this.limitsApi.of(() => this.botId());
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
  private readonly typed = linkedSignal<LimitsFields>(() =>
    this.limits.hasValue() ? this.limits.value() : EMPTY,
  );
  protected readonly form = form(this.typed);
  protected readonly subtitle = computed(() => {
    if (!this.limits.hasValue()) return '';
    const { used, dailyCalls, held } = this.limits.value();
    const waiting = held === 1 ? '1 wake-up' : `${held} wake-ups`;
    return (
      `${used} of ${dailyCalls} calls used today` +
      (held ? ` · ${waiting} held until midnight` : '')
    );
  });
  protected readonly reachedAt = computed(() => {
    const at = this.limits.hasValue() ? this.limits.value().reachedAt : null;
    return at && new Date(at).toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
  });
  /** How many fields the host refused. */
  protected readonly refused = signal(0);
  protected readonly saving = signal(false);
  protected readonly failed = signal<'' | 'some' | 'all'>('');

  constructor() {
    reloadOnChange(this.bot, () => this.connection.revision('bots'));
  }

  protected reload(): void {
    if (this.limits.error()) this.limits.reload();
    if (this.stored.error()) this.stored.reload();
    if (this.storedFolders.error()) this.storedFolders.reload();
  }

  protected discard(): void {
    this.failed.set('');
    this.refused.set(0);
    this.form().reset(this.limits.hasValue() ? this.limits.value() : EMPTY);
    this.times.set(this.stored.hasValue() ? this.stored.value().times : []);
    this.folders.set(this.storedFolders.hasValue() ? this.storedFolders.value().paths : []);
  }

  protected async save(): Promise<void> {
    if (this.saving()) return;
    this.failed.set('');
    this.refused.set(0);
    this.saving.set(true);
    let some = false;
    try {
      // The limits first: only they can still be refused.
      if (this.limitsChanged()) {
        if (!(await this.saveLimits())) return;
        some = true;
      }
      if (this.folders() !== this.storedFolders.value()?.paths) {
        this.storedFolders.set(
          await firstValueFrom(this.foldersApi.save(this.botId(), this.folders())),
        );
        some = true;
      }
      if (this.times() !== this.stored.value()?.times) {
        this.stored.set(await firstValueFrom(this.api.save(this.botId(), this.times())));
      }
      this.toasts.show({ tone: 'success', title: 'Limits saved' });
    } catch {
      this.failed.set(some ? 'some' : 'all');
    } finally {
      this.saving.set(false);
    }
  }

  private limitsChanged(): boolean {
    const [typed, limits] = [this.typed(), this.limits.value()];
    return (Object.keys(EMPTY) as (keyof LimitsFields)[]).some(
      (field) => typed[field] !== limits?.[field],
    );
  }

  /** False when the host refused a field, which then says why. */
  private async saveLimits(): Promise<boolean> {
    let failure: unknown;
    const saved = await submit(this.form, async () => {
      try {
        this.limits.set(await firstValueFrom(this.limitsApi.save(this.botId(), this.typed())));
        return undefined;
      } catch (error) {
        const errors = refusedFields(error as HttpErrorResponse, {
          stepsPerWakeUp: this.form.stepsPerWakeUp,
          dailyCalls: this.form.dailyCalls,
          heartbeatMinutes: this.form.heartbeatMinutes,
          runningStallMinutes: this.form.runningStallMinutes,
          queuedStallMinutes: this.form.queuedStallMinutes,
        });
        this.refused.set(errors?.length ?? 0);
        if (!errors) failure = error;
        return errors;
      }
    });
    if (failure) throw failure;
    return saved;
  }
}
