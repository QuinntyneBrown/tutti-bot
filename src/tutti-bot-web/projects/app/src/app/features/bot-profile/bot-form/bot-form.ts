import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import {
  Button,
  Card,
  Form,
  FormActions,
  FormField,
  InlineMessage,
  TextField,
  Textarea,
  ToastService,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { type Bot } from '../../bots/bot';
import { type BotEdit } from '../bot-edit';
import { BotProfileApi } from '../bot-profile-api';

const same = (one: BotEdit, other: BotEdit) =>
  one.name === other.name && one.purpose === other.purpose && one.agentsFile === other.agentsFile;

/** The owner's own words about a bot. What is typed stays until it is saved or discarded. */
@Component({
  selector: 'app-bot-form',
  templateUrl: './bot-form.html',
  styleUrl: './bot-form.scss',
  imports: [
    BoundField,
    Button,
    Card,
    Form,
    FormActions,
    FormField,
    InlineMessage,
    TextField,
    Textarea,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotForm {
  private readonly api = inject(BotProfileApi);
  private readonly toasts = inject(ToastService);
  protected readonly connection = inject(HostConnection);

  readonly bot = input.required<Bot>();
  readonly saved = output<void>();

  private readonly stored = computed<BotEdit>(
    () => ({
      name: this.bot().name,
      purpose: this.bot().purpose,
      agentsFile: this.bot().agentsFile,
    }),
    { equal: same },
  );
  private readonly edit = linkedSignal<BotEdit, BotEdit>({
    source: this.stored,
    // A change made elsewhere replaces only what the owner has not touched here.
    computation: (now, before) =>
      before && !same(before.value, before.source) ? before.value : now,
  });
  protected readonly form = form(this.edit);
  protected readonly failed = signal(false);
  protected readonly wrong = computed(
    () =>
      [this.form.name, this.form.purpose, this.form.agentsFile].filter(
        (field) => field().errors().length > 0,
      ).length,
  );

  protected discard(): void {
    this.failed.set(false);
    this.form().reset(this.stored());
  }

  protected save(): void {
    this.failed.set(false);
    void submit(this.form, async () => {
      try {
        const bot = await firstValueFrom(this.api.save(this.bot().id, this.edit()));
        this.toasts.show({
          tone: 'success',
          title: 'Saved',
          text: `${bot.name}’s next prompt uses the new text.`,
        });
        this.edit.set({ name: bot.name, purpose: bot.purpose, agentsFile: bot.agentsFile });
        this.saved.emit();
        return undefined;
      } catch (error) {
        const { name, purpose, agentsFile } = this.form;
        const errors = refusedFields(error as HttpErrorResponse, { name, purpose, agentsFile });
        if (!errors) this.failed.set(true);
        return errors;
      }
    });
  }
}
