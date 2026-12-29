// Traces to: L2-001, L2-041
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { BotsPage } from './bots-page';

const SCOUT = { id: 'b1', name: 'Scout', purpose: 'Watch synthetic prices', status: 'Active' };

describe('BotsPage', () => {
  let fixture: ComponentFixture<BotsPage>;
  let server: HttpTestingController;
  let page: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    server = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(BotsPage);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    await settle();
  });

  // `whenStable` would wait for the requests the test answers itself, so the application is ticked instead.
  async function settle(): Promise<void> {
    TestBed.tick();
    await new Promise((resolve) => setTimeout(resolve));
    TestBed.tick();
  }

  async function answer(bots: unknown[]): Promise<void> {
    server.expectOne('/api/bots').flush(bots);
    await settle();
  }

  function button(label: string): HTMLButtonElement {
    return [...document.querySelectorAll('button')].find((b) => b.textContent?.trim() === label)!;
  }

  function type(selector: string, value: string): void {
    const field = page.querySelector<HTMLInputElement>(selector)!;
    field.value = value;
    field.dispatchEvent(new Event('input'));
  }

  it('invites the owner to create the first bot', async () => {
    await answer([]);

    expect(page.textContent).toContain('No bots yet');
    expect(button('Create your first bot')).toBeTruthy();
  });

  it('lists each bot with its purpose, status and chat link', async () => {
    await answer([SCOUT]);

    expect(page.querySelector('h2')?.textContent).toContain('Scout');
    expect(page.textContent).toContain('Watch synthetic prices');
    expect(page.textContent).toContain('Active');
    expect(page.querySelector('a[href="/bots/b1/chat"]')?.textContent).toContain('Chat with Scout');
  });

  it('creates a bot and lists it', async () => {
    await answer([]);
    button('Create your first bot').click();
    await settle();
    type('input', 'Scout');
    type('textarea', 'Watch synthetic prices');
    await settle();

    button('Create bot').click();
    await settle();
    const request = server.expectOne({ method: 'POST', url: '/api/bots' });
    expect(request.request.body).toEqual({ name: 'Scout', purpose: 'Watch synthetic prices' });
    request.flush(SCOUT, { status: 201, statusText: 'Created' });
    await settle();
    await answer([SCOUT]);

    expect(page.querySelector('[role="dialog"]')).toBeNull();
    expect(page.textContent).toContain('Chat with Scout');
  });

  it('shows why the host refused a name and keeps what was typed', async () => {
    await answer([]);
    button('Create your first bot').click();
    await settle();
    type('input', 'Scout');
    type('textarea', 'Watch');
    await settle();

    button('Create bot').click();
    await settle();
    server
      .expectOne({ method: 'POST', url: '/api/bots' })
      .flush(
        { errors: { name: ['A bot is already called Scout.'] } },
        { status: 400, statusText: 'Bad' },
      );
    await settle();

    expect(page.textContent).toContain('A bot is already called Scout.');
    expect(page.querySelector('input')?.value).toBe('Scout');
  });

  it('offers to try again when the list cannot load', async () => {
    server.expectOne('/api/bots').flush(null, { status: 500, statusText: 'Error' });
    await settle();

    button('Try again').click();
    await settle();

    await answer([SCOUT]);
    expect(page.textContent).toContain('Scout');
  });

  it('pauses an active bot and resumes a paused bot', async () => {
    await answer([SCOUT]);
    button('Pause').click();
    await settle();
    server.expectOne({ method: 'POST', url: '/api/bots/b1/pause' }).flush({ ...SCOUT, status: 'Paused' });
    await settle();
    await answer([{ ...SCOUT, status: 'Paused' }]);

    expect(page.textContent).toContain('Paused');
    button('Resume').click();
    await settle();
    server.expectOne({ method: 'POST', url: '/api/bots/b1/resume' }).flush(SCOUT);
    await settle();
    await answer([SCOUT]);

    expect(page.textContent).toContain('Active');
  });
});
