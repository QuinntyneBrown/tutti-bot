import { ChangeDetectionStrategy, Component, booleanAttribute, input } from '@angular/core';

/**
 * A row that selects what a `tutti-split-view` shows beside it (design system "Selectable row"):
 * `<ul tutti-list><li><button tutti-selectable-row label="…" meta="…" selected></button></li></ul>`.
 * Long text wraps, and the trailing content (a kind tag or badge) wraps below on a phone.
 */
@Component({
  selector: 'button[tutti-selectable-row]',
  templateUrl: './selectable-row.html',
  styleUrl: './selectable-row.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    type: 'button',
    class: 'list__item list__item--interactive list__item--wrap list__item--selectable',
    '[class.list__item--stack]': 'stack()',
    '[attr.aria-current]': 'selected() ? "true" : null',
  },
})
export class SelectableRow {
  readonly label = input.required<string>();
  readonly meta = input<string>();
  /** A clock time or a duration at the end of the row. */
  readonly time = input<string>();
  readonly selected = input(false, { transform: booleanAttribute });
  /** On a phone, puts the text on its own line below the lead. */
  readonly stack = input(false, { transform: booleanAttribute });
}
