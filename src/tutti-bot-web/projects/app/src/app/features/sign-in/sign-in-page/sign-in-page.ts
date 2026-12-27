import { ChangeDetectionStrategy, Component, computed, effect, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { CenteredScreen, ErrorPage, Lockup } from '@tutti/components';
import { Session } from '../../../core/session/session';

@Component({
  selector: 'app-sign-in-page',
  templateUrl: './sign-in-page.html',
  styleUrl: './sign-in-page.scss',
  imports: [CenteredScreen, ErrorPage, Lockup],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInPage {
  private readonly session = inject(Session);
  private readonly router = inject(Router);
  private readonly fragment = toSignal(inject(ActivatedRoute).fragment);

  protected readonly message = computed(() => {
    switch (this.fragment()) {
      case 'used':
        return {
          heading: 'That link has been used',
          text: 'Each sign-in link works once. Make a new one in a terminal.',
        };
      case 'expired':
        return {
          heading: 'You were signed out',
          text: 'This page wasn’t used for 12 hours. Make a new link in a terminal to carry on.',
        };
      default:
        return {
          heading: 'Open Tutti Bot from this computer',
          text: 'You’re not signed in. Run this in a terminal; it opens a link that works once, for 60 seconds.',
        };
    }
  });

  constructor() {
    effect(() => {
      const fragment = this.fragment();
      if (!fragment?.startsWith('token=')) return;
      this.session.adopt(fragment.slice('token='.length));
      // Replacing the address takes the token out of it and out of the history.
      void this.router.navigateByUrl('/bots', { replaceUrl: true });
    });
  }
}
