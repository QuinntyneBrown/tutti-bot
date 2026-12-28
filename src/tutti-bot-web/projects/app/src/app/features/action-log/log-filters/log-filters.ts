import { ChangeDetectionStrategy, Component, computed, input, model } from '@angular/core';
import { FormField, FormRow, Select, type SelectOption } from '@tutti/components';
import { type Bot } from '../../bots/bot';
import { type ActionFilter } from '../action-filter';
import { OUTCOMES } from '../action-outcome';

/** Narrows the action log by bot, kind and outcome. */
@Component({
  selector: 'app-log-filters',
  templateUrl: './log-filters.html',
  styleUrl: './log-filters.scss',
  imports: [FormField, FormRow, Select],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LogFilters {
  readonly bots = input.required<readonly Bot[]>();
  readonly kinds = input.required<readonly string[]>();
  readonly filter = model.required<ActionFilter>();

  protected readonly botOptions = computed<readonly SelectOption[]>(() => [
    { value: '', label: 'All bots' },
    ...this.bots().map(({ id, name }) => ({ value: id, label: name })),
  ]);
  protected readonly kindOptions = computed<readonly SelectOption[]>(() => [
    { value: '', label: 'All kinds' },
    ...this.kinds().map((value) => ({ value })),
  ]);
  protected readonly outcomes: readonly SelectOption[] = [
    { value: '', label: 'All outcomes' },
    ...OUTCOMES.map((value) => ({ value })),
  ];

  protected set(change: Partial<ActionFilter>): void {
    this.filter.update((filter) => ({ ...filter, ...change }));
  }
}
