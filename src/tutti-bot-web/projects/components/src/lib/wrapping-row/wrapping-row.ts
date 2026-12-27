import { ChangeDetectionStrategy, Component, booleanAttribute, input } from '@angular/core';

/**
 * A list row whose controls wrap below its text on a phone instead of squeezing it (design
 * system "Wrapping row"): `<li tutti-wrapping-row label="…" meta="…"><button …></li>`. With
 * `stack`, the text takes its own line below the lead.
 */
@Component({
  selector: 'li[tutti-wrapping-row]',
  templateUrl: './wrapping-row.html',
  styleUrl: './wrapping-row.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'list__item list__item--wrap',
    '[class.list__item--stack]': 'stack()',
  },
})
export class WrappingRow {
  readonly label = input.required<string>();
  readonly meta = input<string>();
  readonly stack = input(false, { transform: booleanAttribute });
}
