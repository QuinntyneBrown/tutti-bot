import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Card, List, ListItem, StatusLabel, type StatusLabelValue } from '@tutti/components';
import { type Progress, type ProgressState } from '../progress';

const LABELS: Readonly<Record<ProgressState, StatusLabelValue>> = {
  Running: 'Running',
  Queued: 'Queued',
  Waiting: 'Blocked',
  Done: 'Succeeded',
  Failed: 'Failed',
};

/** The jobs and actions of one progress answer, each with its state. */
@Component({
  selector: 'app-progress-list',
  templateUrl: './progress-list.html',
  styleUrl: './progress-list.scss',
  imports: [Card, List, ListItem, StatusLabel],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProgressList {
  readonly progress = input.required<Progress>();

  protected readonly labels = LABELS;
}
