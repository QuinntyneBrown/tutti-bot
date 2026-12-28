import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export type InlineStatusTone = 'neutral' | 'success' | 'warning' | 'danger';

/**
 * One thing's state in a word or two, in a row or beside a heading (design system `.inline-status`).
 * The words carry the meaning, not the colour. `<tutti-inline-status tone="success">Active</tutti-inline-status>`
 */
@Component({
  selector: 'tutti-inline-status',
  templateUrl: './inline-status.html',
  styleUrl: './inline-status.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { '[class]': '"inline-status inline-status--" + tone()' },
})
export class InlineStatus {
  readonly tone = input<InlineStatusTone>('neutral');
}
