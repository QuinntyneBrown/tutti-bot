import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-approvals-page',
  templateUrl: './approvals-page.html',
  styleUrl: './approvals-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApprovalsPage {}
