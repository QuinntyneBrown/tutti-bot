import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-watchlist-page',
  templateUrl: './watchlist-page.html',
  styleUrl: './watchlist-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WatchlistPage {}
