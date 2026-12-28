import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  model,
  output,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import {
  Button,
  Dialog,
  DialogFooter,
  FormField,
  FormRow,
  InlineMessage,
  Select,
  TextField,
  Textarea,
  type SelectOption,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type FieldErrors } from '../../../shared/field-errors';
import { refusedFields } from '../../../shared/refused-fields';
import { type GoalStatus } from '../goal-fields';
import { GoalsApi } from '../goals-api';

const EMPTY = { title: '', description: '', status: 'Active', followUpOn: '' };
const STATUSES: readonly SelectOption[] = [
  { value: 'Active' },
  { value: 'Paused' },
  { value: 'Done' },
];

/** Adds a goal. A refused or failed save keeps the dialog and its text. */
@Component({
  selector: 'app-goal-dialog',
  templateUrl: './goal-dialog.html',
  styleUrl: './goal-dialog.scss',
  imports: [
    BoundField,
    Button,
    Dialog,
    DialogFooter,
    FormField,
    FormRow,
    InlineMessage,
    Select,
    TextField,
    Textarea,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GoalDialog {
  private readonly api = inject(GoalsApi);
  protected readonly connection = inject(HostConnection);

  readonly botId = input.required<string>();
  readonly open = model(false);
  readonly saved = output<void>();

  private readonly goal = signal(EMPTY);
  protected readonly form = form(this.goal);
  protected readonly statuses = STATUSES;
  protected readonly failed = signal(false);
  /** Why no more active goals fit: the limit, then what to do. */
  private readonly full = signal<string | null>(null);
  protected readonly limit = computed(() => {
    const said = this.full();
    if (!said) return null;
    const end = said.indexOf('.') + 1;
    return { lead: said.slice(0, end), text: said.slice(end).trim() };
  });

  /** The next opening starts empty. */
  protected close(): void {
    this.open.set(false);
    this.clear();
    this.form().reset(EMPTY);
  }

  protected save(): void {
    this.clear();
    void submit(this.form, async () => {
      const { status, followUpOn, ...text } = this.goal();
      try {
        await firstValueFrom(
          this.api.add(this.botId(), {
            ...text,
            status: status as GoalStatus,
            followUpOn: followUpOn || null,
          }),
        );
      } catch (error) {
        return this.refused(error as HttpErrorResponse);
      }
      this.close();
      this.saved.emit();
      return undefined;
    });
  }

  private refused(error: HttpErrorResponse) {
    const { title, description, followUpOn } = this.form;
    const errors = refusedFields(error, { title, description, followUpOn });
    const said: FieldErrors | undefined = error.error?.errors;
    if (!errors) this.full.set(said?.['status']?.[0] ?? null);
    this.failed.set(!errors && !this.full());
    return errors;
  }

  private clear(): void {
    this.failed.set(false);
    this.full.set(null);
  }
}
