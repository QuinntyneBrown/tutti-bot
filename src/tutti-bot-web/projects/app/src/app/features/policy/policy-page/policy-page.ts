import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import { Router } from '@angular/router';
import {
  Button,
  Card,
  Form,
  FormActions,
  FormField,
  InlineMessage,
  NumberField,
  Select,
  Skeleton,
  ToastService,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { BotsApi } from '../../bots/bots-api';
import { type ApprovalLifetime } from '../approval-lifetime';
import { PolicyApi } from '../policy-api';
import { type PolicyDecision } from '../policy-decision';
import { PolicyList } from '../policy-list/policy-list';

/** Which actions run and which ask, for every bot or for one. Changes stay until saved or discarded. */
@Component({
  selector: 'app-policy-page',
  templateUrl: './policy-page.html',
  styleUrl: './policy-page.scss',
  imports: [
    BoundField,
    Button,
    Card,
    Form,
    FormActions,
    FormField,
    InlineMessage,
    NumberField,
    PolicyList,
    Select,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PolicyPage {
  private readonly api = inject(PolicyApi);
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  /** Whose overrides show, from the address; without it what applies to every bot. */
  readonly bot = input<string>();
  protected readonly botId = computed(() => this.bot() ?? '');

  protected readonly bots = inject(BotsApi).list();
  private readonly known = computed(() => (this.bots.hasValue() ? this.bots.value() : []));
  protected readonly who = computed(() => [
    { value: '', label: 'All bots' },
    ...this.known().map(({ id, name }) => ({ value: id, label: name })),
  ]);
  protected readonly botName = computed(
    () => this.known().find(({ id }) => id === this.botId())?.name ?? 'the bot',
  );

  protected readonly rules = this.api.of(() => this.botId());
  protected readonly lifetime = this.api.lifetime();
  protected readonly choices = linkedSignal<Readonly<Record<string, string>>>(() => this.stored());
  protected readonly form = form(
    linkedSignal<ApprovalLifetime>(() =>
      this.lifetime.hasValue() ? this.lifetime.value() : { hours: null },
    ),
  );
  /** The outside actions that would not wait for the owner: "send email and spend money". */
  protected readonly unasked = computed(() => {
    const rules = this.rules.hasValue() ? this.rules.value() : [];
    const titles = rules
      .filter(({ kind, outside, default: usual }) => {
        const choice = this.choices()[kind];
        return outside && (choice === 'Default' ? usual : choice) === 'Run';
      })
      .map(({ title }) => title[0].toLowerCase() + title.slice(1));
    return new Intl.ListFormat('en-GB').format(titles);
  });
  protected readonly saving = signal(false);
  protected readonly failed = linkedSignal<string, '' | 'some' | 'all'>({
    source: this.botId,
    computation: () => '',
  });

  protected show(botId: string): void {
    void this.router.navigate([], { queryParams: { bot: botId || null } });
  }

  protected choose({ kind, choice }: { kind: string; choice: string }): void {
    this.choices.update((choices) => ({ ...choices, [kind]: choice }));
  }

  protected reload(): void {
    if (this.rules.error()) this.rules.reload();
    if (this.lifetime.error()) this.lifetime.reload();
  }

  protected discard(): void {
    this.failed.set('');
    this.choices.set(this.stored());
    this.form().reset(this.lifetime.hasValue() ? this.lifetime.value() : { hours: null });
  }

  protected async save(): Promise<void> {
    if (this.saving()) return;
    this.failed.set('');
    this.saving.set(true);
    let some = false;
    try {
      // The lifetime first: only it can still be refused.
      if (this.form().value().hours !== this.lifetime.value()?.hours) {
        if (!(await this.saveLifetime())) return;
        some = true;
      }
      const changes = this.changes();
      if (Object.keys(changes).length > 0) {
        this.rules.set(await firstValueFrom(this.api.save(this.botId(), changes)));
      }
      this.toasts.show({
        tone: 'success',
        title: 'Policy saved',
        text: 'It applies to actions proposed from now on.',
      });
    } catch {
      this.failed.set(some ? 'some' : 'all');
    } finally {
      this.saving.set(false);
    }
  }

  /** The choices as they are saved. */
  private stored(): Readonly<Record<string, string>> {
    const rules = this.rules.hasValue() ? this.rules.value() : [];
    return Object.fromEntries(
      rules.map(({ kind, default: usual, own }) => [
        kind,
        this.botId() ? (own ?? 'Default') : usual,
      ]),
    );
  }

  private changes(): Record<string, PolicyDecision | null> {
    const stored = this.stored();
    return Object.fromEntries(
      Object.entries(this.choices())
        .filter(([kind, choice]) => choice !== stored[kind])
        .map(([kind, choice]) => [kind, choice === 'Default' ? null : (choice as PolicyDecision)]),
    );
  }

  /** False when the host refused it, and the field then says why. */
  private async saveLifetime(): Promise<boolean> {
    let failure: unknown;
    const saved = await submit(this.form, async () => {
      try {
        const lifetime = this.form().value();
        this.lifetime.set(await firstValueFrom(this.api.saveLifetime(lifetime)));
        return undefined;
      } catch (error) {
        const errors = refusedFields(error as HttpErrorResponse, { hours: this.form.hours });
        if (!errors) failure = error;
        return errors;
      }
    });
    if (failure) throw failure;
    return saved;
  }
}
