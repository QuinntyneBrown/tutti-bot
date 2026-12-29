// Traces to: L2-059 (signing in with a one-use link)
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { Session } from '../../../core/session/session';
import { SignInPage } from './sign-in-page';

describe('SignInPage', () => {
  beforeEach(() =>
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([
          { path: 'sign-in', component: SignInPage },
          { path: 'bots', children: [] },
          { path: 'settings', children: [] },
          { path: 'policy', children: [] },
          { path: 'setup', children: [] },
        ]),
      ],
    }),
  );

  afterEach(() => {
    localStorage.clear();
    sessionStorage.clear();
  });

  async function open(...urls: string[]): Promise<HTMLElement> {
    const harness = await RouterTestingHarness.create();
    for (const url of urls) {
      await harness.navigateByUrl(url);
      await harness.fixture.whenStable();
    }
    return harness.fixture.nativeElement as HTMLElement;
  }

  it('takes the token from the fragment, removes it and opens the bots', async () => {
    await open('/sign-in#token=secret');

    expect(TestBed.inject(Session).token()).toBe('secret');
    expect(TestBed.inject(Router).url).toBe('/bots');
  });

  it('returns to the saved relative route after signing in with a fresh link', async () => {
    await open('/sign-in?returnUrl=/settings#expired', '/sign-in#token=fresh');

    expect(TestBed.inject(Session).token()).toBe('fresh');
    expect(TestBed.inject(Router).url).toBe('/settings');
  });

  it.each(['https://evil.example', '//evil.example', 'settings'])(
    'ignores unsafe returnUrl %s',
    async (unsafe) => {
      await open(`/sign-in?returnUrl=${encodeURIComponent(unsafe)}`, '/sign-in#token=fresh');

      expect(TestBed.inject(Router).url).toBe('/bots');
    },
  );

  it.each([
    ['/sign-in', 'Open Tutti Bot from this computer'],
    ['/sign-in#used', 'That link has been used'],
    ['/sign-in#late', 'That link has expired'],
    ['/sign-in#expired', 'You were signed out'],
    ['/sign-in#refused', 'That change was refused'],
  ])('explains %s', async (url, heading) => {
    const page = await open(url);

    expect(page.querySelector('h1')?.textContent).toContain(heading);
    expect(page.textContent).toContain('tutti-bot open');
  });
});
