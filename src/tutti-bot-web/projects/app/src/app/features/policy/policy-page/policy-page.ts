import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-policy-page',
  templateUrl: './policy-page.html',
  styleUrl: './policy-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PolicyPage {}
