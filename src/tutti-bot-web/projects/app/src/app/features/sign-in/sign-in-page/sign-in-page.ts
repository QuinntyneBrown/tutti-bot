import { ChangeDetectionStrategy, Component, computed, effect, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import {
  AppFrame,
  Button,
  CodeBlock,
  ErrorPage,
  Spinner,
  ThemeToggle,
  TopBar,
} from '@tutti/components';
import { rememberReturnUrl, takeReturnUrl } from '../../../core/session/return-url';
import { Session } from '../../../core/session/session';
import { HostWatch } from '../host-watch';
import { SIGN_IN, SIGN_IN_MESSAGES } from '../sign-in-messages';

@Component({
  selector: 'app-sign-in-page',
  templateUrl: './sign-in-page.html',
  styleUrl: './sign-in-page.scss',
  imports: [AppFrame, Button, CodeBlock, ErrorPage, Spinner, ThemeToggle, TopBar],
  providers: [HostWatch],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInPage {
  private readonly session = inject(Session);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly fragment = toSignal(this.route.fragment);

  protected readonly host = inject(HostWatch);
  protected readonly signingIn = computed(() => !!this.fragment()?.startsWith('token='));
  protected readonly message = computed(() => SIGN_IN_MESSAGES[this.fragment() ?? ''] ?? SIGN_IN);

  constructor() {
    effect(() => {
      rememberReturnUrl(this.route.snapshot.queryParamMap.get('returnUrl'));
      const fragment = this.fragment();
      if (!fragment?.startsWith('token=')) return;
      this.session.adopt(fragment.slice('token='.length));
      // Replacing the address takes the token out of it and out of the history.
      const saved = takeReturnUrl();
      const first = this.route.snapshot.queryParamMap.get('next') === 'setup';
      void this.router.navigateByUrl(saved ?? (first ? '/setup' : '/bots'), { replaceUrl: true });
    });
  }
}
