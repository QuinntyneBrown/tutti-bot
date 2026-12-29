// Traces to: L2-041
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';
import { EventStream } from './core/events/event-stream';
import { FakeEventStream } from './core/events/fake-event-stream';
import { HostConnection } from './core/events/host-connection';
import { Session } from './core/session/session';

describe('routes', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes, withComponentInputBinding()),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: EventStream, useValue: new FakeEventStream() },
      ],
    });
  });

  afterEach(() => {
    TestBed.inject(HostConnection).stop();
    localStorage.clear();
  });

  it('sends a visitor without a session to sign in', async () => {
    const harness = await RouterTestingHarness.create();

    await harness.navigateByUrl('/bots');

    expect(TestBed.inject(Router).url).toBe('/sign-in?returnUrl=%2Fbots');
  });

  it.each([
    ['/setup', 'Set up Tutti Bot'],
    ['/bots/b1/profile', 'Bot'],
    ['/bots/b1/goals', 'Bot'],
    ['/bots/b1/limits', 'Bot'],
    ['/meetings', 'Meetings'],
    ['/meetings/m1', 'Meeting'],
    ['/approvals', 'Approvals'],
    ['/approvals/a1', 'Approvals'],
    ['/jobs', 'Jobs'],
    ['/log', 'Action log'],
    ['/bots/b1/memories', 'Memories'],
    ['/bots/b1/watchlist', 'Watchlist'],
    ['/records/contacts', 'Shared records'],
    ['/channels', 'Channels'],
    ['/policy', 'Policy'],
    ['/settings', 'Settings'],
    ['/health', 'Health'],
    ['/nowhere', 'Page not found'],
  ])('has a screen at %s', async (url, heading) => {
    TestBed.inject(Session).adopt('secret');
    const harness = await RouterTestingHarness.create();

    await harness.navigateByUrl(url);
    // Not `whenStable`: a screen may still wait for the host, and has its heading by then.
    TestBed.tick();
    await new Promise((resolve) => setTimeout(resolve));
    TestBed.tick();

    expect(harness.fixture.nativeElement.querySelector('h1')?.textContent).toContain(heading);
  });
});
