import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-meetings-page',
  templateUrl: './meetings-page.html',
  styleUrl: './meetings-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MeetingsPage {}
