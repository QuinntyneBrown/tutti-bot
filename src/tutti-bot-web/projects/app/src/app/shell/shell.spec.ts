// Traces to: L2-041, L2-065
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed, type ComponentFixture } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { EventStream } from '../core/events/event-stream';
import { FakeEventStream } from '../core/events/fake-event-stream';
import { Shell } from './shell';

describe('Shell', () => {
  let fixture: ComponentFixture<Shell>;
  let page: HTMLElement;
  let stream: FakeEventStream;

  beforeEach(async () => {
    vi.useFakeTimers();
    stream = new FakeEventStream();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: EventStream, useValue: stream },
      ],
    });
    fixture = TestBed.createComponent(Shell);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    await TestBed.inject(Router).navigateByUrl('/bots/b1/chat');
    await vi.advanceTimersByTimeAsync(0);
  });

  afterEach(() => {
    fixture.destroy();
    vi.useRealTimers();
  });

  function link(label: string): HTMLAnchorElement {
    return [...page.querySelectorAll('nav a')].find(
      (a) => a.textContent?.trim() === label,
    ) as HTMLAnchorElement;
  }

  it('shows every area and marks the current one', () => {
    expect([...page.querySelectorAll('nav a')].map((a) => a.textContent?.trim())).toEqual([
      'Bots',
      'Chat',
      'Meetings',
      'Approvals',
      'Jobs',
      'Action log',
      'Memories',
      'Watchlist',
      'Shared records',
      'Channels',
      'Policy',
      'Settings',
      'Health',
    ]);
    expect(link('Chat').getAttribute('aria-current')).toBe('page');
    expect(link('Bots').getAttribute('aria-current')).toBeNull();
  });

  it('keeps the last count of waiting requests while the host does not answer', async () => {
    const server = TestBed.inject(HttpTestingController);
    const newest = {
      id: 'r',
      bot: 'Pippa',
      kind: 'job.run',
      title: 'Run a general job',
      values: {},
      expiresAt: '2026-12-28T10:00:00Z',
    };
    server.expectOne('/api/approvals/count').flush({ waiting: 2, newest });
    await vi.advanceTimersByTimeAsync(0);
    expect(page.querySelector('a[aria-label="2 approvals waiting"]')?.getAttribute('href')).toBe(
      '/approvals',
    );
    expect(page.querySelector('nav [aria-label="2 waiting"]')?.textContent).toBe('2');
    expect(page.querySelector('tutti-toast')).toBeNull();

    stream.emit('heartbeat');
    await vi.advanceTimersByTimeAsync(0);
    server.expectOne('/api/approvals/count').error(new ProgressEvent('error'));
    await vi.advanceTimersByTimeAsync(0);
    expect(page.querySelector('a[aria-label="2 approvals waiting"]')).not.toBeNull();

    stream.emit('changed', { area: 'approvals' });
    await vi.advanceTimersByTimeAsync(0);
    server
      .expectOne('/api/approvals/count')
      .flush({ waiting: 3, newest: { ...newest, expiresAt: '2026-12-28T11:00:00Z' } });
    await vi.advanceTimersByTimeAsync(0);
    expect(page.querySelector('tutti-toast')?.textContent).toContain('Pippa needs your approval');
  });

  it('opens a screen without reloading the page', async () => {
    link('Jobs').click();
    await vi.advanceTimersByTimeAsync(0);

    expect(TestBed.inject(Router).url).toBe('/jobs');
  });

  it('opens the navigation from the menu button and closes it after a choice', async () => {
    page.querySelector<HTMLButtonElement>('[aria-label="Open navigation"]')!.click();
    await vi.advanceTimersByTimeAsync(0);
    const drawer = page.querySelector('[role="dialog"]')!;
    expect(drawer).toBeTruthy();

    (drawer.querySelector('a[href="/health"]') as HTMLAnchorElement).click();
    await vi.advanceTimersByTimeAsync(0);

    expect(page.querySelector('[role="dialog"]')).toBeNull();
  });

  it('says when the host stops answering', async () => {
    expect(page.textContent).not.toContain('Tutti Bot’s host isn’t answering');

    await vi.advanceTimersByTimeAsync(10_000);
    TestBed.tick();

    expect(page.textContent).toContain('Tutti Bot’s host isn’t answering');
  });
});
