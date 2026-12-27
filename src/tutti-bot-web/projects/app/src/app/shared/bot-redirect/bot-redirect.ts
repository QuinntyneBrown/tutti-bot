import { ChangeDetectionStrategy, Component, effect, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Alert, Button, EmptyState, Skeleton } from '@tutti/components';
import { BotsApi } from '../../features/bots/bots-api';

/** For a sidebar link to a screen of one bot: opens it for the first bot. */
@Component({
  selector: 'app-bot-redirect',
  templateUrl: './bot-redirect.html',
  styleUrl: './bot-redirect.scss',
  imports: [Alert, Button, EmptyState, RouterLink, Skeleton],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotRedirect {
  private readonly router = inject(Router);

  /** The last part of the bot's address, from the route's data. */
  readonly section = input.required<string>();

  protected readonly bots = inject(BotsApi).list();

  constructor() {
    effect(() => {
      const first = this.bots.hasValue() ? this.bots.value()[0] : undefined;
      if (!first) return;
      void this.router.navigate(['/bots', first.id, this.section()], { replaceUrl: true });
    });
  }
}
