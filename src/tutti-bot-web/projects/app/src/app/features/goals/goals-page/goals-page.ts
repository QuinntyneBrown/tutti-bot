import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-goals-page',
  templateUrl: './goals-page.html',
  styleUrl: './goals-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GoalsPage {}
