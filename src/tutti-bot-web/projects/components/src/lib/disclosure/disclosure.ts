import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/**
 * Details that open under their summary (design system `.disclosure`), on a native `<details>`:
 * `<details tutti-disclosure summary="How to configure a profile">…</details>`.
 */
@Component({
  selector: 'details[tutti-disclosure]',
  templateUrl: './disclosure.html',
  styleUrl: './disclosure.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'disclosure' },
})
export class Disclosure {
  readonly summary = input.required<string>();
}
