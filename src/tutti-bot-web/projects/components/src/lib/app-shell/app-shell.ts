import { ChangeDetectionStrategy, Component, ViewEncapsulation, input } from '@angular/core';

/**
 * The frame of a product with many pages (design system "App shell"), inside a
 * `tutti-app-frame` under the top bar: the sidebar navigation beside the main column, which
 * holds `[tuttiAppShellHeader]` (the page header) and then the page's content. In the top bar,
 * the button that opens the navigation takes `.app-shell__menu`, which hides it from 992px.
 */
@Component({
  selector: 'tutti-app-shell',
  templateUrl: './app-shell.html',
  styleUrl: './app-shell.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  encapsulation: ViewEncapsulation.None,
  host: { class: 'sidebar-layout app-shell__body' },
})
export class AppShell {
  /** The id of the main landmark, which the skip link targets. */
  readonly mainId = input('main');
}
