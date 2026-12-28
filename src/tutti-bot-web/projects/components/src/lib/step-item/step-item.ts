import { ChangeDetectionStrategy, Component } from '@angular/core';

/** One step of `<tutti-steps>`: its text is kept in one span, so it wraps as prose beside the number. */
@Component({
  selector: 'li[tuttiStep]',
  templateUrl: './step-item.html',
  styleUrl: './step-item.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'steps__item' },
})
export class StepItem {}
