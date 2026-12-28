import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  model,
  output,
  signal,
  untracked,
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
import { type Goal } from '../goal';
import { type GoalStatus } from '../goal-fields';
import { GoalsApi } from '../goals-api';

const EMPTY = { title: '', description: '', status: 'Active', followUpOn: '', place: '' };
const STATUSES: readonly SelectOption[] = [
  { value: 'Active' },
  { value: 'Paused' },
  { value: 'Done' },
];

/** Adds or edits a goal. A refused or failed save keeps the dialog and its text. */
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
  /** Every goal of the bot, in order. */
  readonly goals = input.required<readonly Goal[]>();
  /** The goal to edit; null adds one. */
  readonly goal = input<Goal | null>(null);
  readonly saved = output<void>();
  readonly deleting = output<Goal>();

  private readonly opened = computed(() => ({ open: this.open(), goal: this.goal() }));
  /** Filled when the dialog opens, so a change elsewhere does not replace what is typed. */
  private readonly fields = linkedSignal(() => {
    const { goal } = this.opened();
    if (!goal) return EMPTY;
    const { title, description, status, followUpOn } = goal;
    return {
      title,
      description,
      status: status as string,
      followUpOn: followUpOn ?? '',
      place: untracked(() => this.placeOf(goal)),
    };
  });
  protected readonly form = form(this.fields);
  protected readonly statuses = STATUSES;
  protected readonly places = computed<readonly SelectOption[]>(() =>
    this.goals().map((_, at, all) => ({ value: `${at + 1}`, label: `${at + 1} of ${all.length}` })),
  );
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

  protected askToDelete(goal: Goal): void {
    this.close();
    this.deleting.emit(goal);
  }

  protected save(): void {
    this.clear();
    void submit(this.form, async () => {
      const { place, status, followUpOn, ...text } = this.fields();
      const edited = { ...text, status: status as GoalStatus, followUpOn: followUpOn || null };
      const goal = this.goal();
      try {
        await firstValueFrom(
          goal
            ? this.api.edit(this.botId(), goal.id, edited, Number(place))
            : this.api.add(this.botId(), edited),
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

  private placeOf(goal: Goal): string {
    return `${this.goals().findIndex(({ id }) => id === goal.id) + 1}`;
  }

  private clear(): void {
    this.failed.set(false);
    this.full.set(null);
  }
}
