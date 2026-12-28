import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { FormField as BoundField, type FieldTree } from '@angular/forms/signals';
import { Card, FormField, FormRow, NumberField, Progress } from '@tutti/components';
import { type LimitsFields } from '../limits-fields';

/** How much a bot may do and how often it checks for changes. Nothing is saved here. */
@Component({
  selector: 'app-limits-form',
  templateUrl: './limits-form.html',
  styleUrl: './limits-form.scss',
  imports: [BoundField, Card, FormField, FormRow, NumberField, Progress],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LimitsForm {
  readonly form = input.required<FieldTree<LimitsFields>>();
  /** Calls used today. */
  readonly used = input.required<number>();
  /** The daily limit as it is saved. */
  readonly most = input.required<number>();
}
