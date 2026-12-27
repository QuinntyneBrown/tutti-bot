import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-channels-page',
  templateUrl: './channels-page.html',
  styleUrl: './channels-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChannelsPage {}
