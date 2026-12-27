import { ChangeDetectionStrategy, Component } from '@angular/core';

/**
 * A list beside what is selected in it (design system "Split view"): `[tuttiSplitList]`, then
 * the detail. Two columns, 5 to 7, from 992px; one column below, list first.
 */
@Component({
  selector: 'tutti-split-view',
  templateUrl: './split-view.html',
  styleUrl: './split-view.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { class: 'split' },
})
export class SplitView {}
