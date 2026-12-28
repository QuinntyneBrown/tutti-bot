import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Banner, Button, InlineMessage } from '@tutti/components';
import { type ReplyState } from '../reply-state';

/** Says why a reply waits or will not come. It stays at the top while the chat scrolls. */
@Component({
  selector: 'app-reply-status',
  templateUrl: './reply-status.html',
  styleUrl: './reply-status.scss',
  imports: [Banner, Button, InlineMessage, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReplyStatus {
  private readonly router = inject(Router);

  readonly botId = input.required<string>();
  readonly botName = input.required<string>();
  readonly reply = input.required<ReplyState>();

  protected readonly tone = computed(() =>
    this.reply().reason === 'Paused' || this.reply().reason === 'StepLimit' ? 'info' : 'warning',
  );

  protected readonly action = computed(() => {
    switch (this.reply().reason) {
      case 'DailyLimit':
        return 'Change limit';
      case 'Setup':
        return 'Set up';
      default:
        return undefined;
    }
  });

  protected act(): void {
    const setUp = this.reply().reason === 'Setup';
    void this.router.navigate(setUp ? ['/setup'] : ['/bots', this.botId(), 'limits']);
  }
}
