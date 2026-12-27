import { ChangeDetectionStrategy, Component } from '@angular/core';
import { EmptyState } from '@tutti/components';

@Component({
  selector: 'app-bot-profile-page',
  templateUrl: './bot-profile-page.html',
  styleUrl: './bot-profile-page.scss',
  imports: [EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotProfilePage {}
