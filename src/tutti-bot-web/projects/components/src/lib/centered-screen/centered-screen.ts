import { ChangeDetectionStrategy, Component, booleanAttribute, input } from '@angular/core';

/**
 * A page outside the app shell, such as setup, on a `<main>`: one centred column
 * (design system "Centred screen"). `narrow` suits a phone-width column.
 */
@Component({
  selector: 'main[tutti-centered-screen]',
  templateUrl: './centered-screen.html',
  styleUrl: './centered-screen.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'screen' },
})
export class CenteredScreen {
  readonly narrow = input(false, { transform: booleanAttribute });
}
