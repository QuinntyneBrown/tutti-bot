// Traces to: L2-041, L2-065
import { TestBed, type ComponentFixture } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { EventStream } from '../core/events/event-stream';
import { FakeEventStream } from '../core/events/fake-event-stream';
import { Shell } from './shell';

describe('Shell', () => {
  let fixture: ComponentFixture<Shell>;
  let page: HTMLElement;

  beforeEach(async () => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        { provide: EventStream, useValue: new FakeEventStream() },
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
    expect(page.textContent).not.toContain('Host not answering');

    await vi.advanceTimersByTimeAsync(10_000);
    TestBed.tick();

    expect(page.textContent).toContain('Host not answering');
  });
});
