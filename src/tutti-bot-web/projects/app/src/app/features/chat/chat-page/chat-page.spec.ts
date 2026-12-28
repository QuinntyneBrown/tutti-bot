// Traces to: L2-013, L2-041, L2-069
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ChatPage } from './chat-page';

const SCOUT = { id: 'b1', name: 'Scout', purpose: 'Watch synthetic prices', status: 'Active' };
const MESSAGES = '/api/bots/b1/messages';

function message(id: string, sender: string, text: string) {
  return { id, sender, text, at: '2026-05-01T09:12:00Z', untrusted: false, progress: null };
}

describe('ChatPage', () => {
  let fixture: ComponentFixture<ChatPage>;
  let server: HttpTestingController;
  let page: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    server = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ChatPage);
    fixture.componentRef.setInput('botId', 'b1');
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

  async function load(
    items: unknown[],
    more = false,
    reply = { pending: false, reason: null, detail: null, queuedSince: null },
  ) {
    server.expectOne('/api/bots/b1').flush(SCOUT);
    server.expectOne(MESSAGES).flush({ items, more, reply });
    await settle();
  }

  function type(value: string): void {
    const field = page.querySelector('textarea')!;
    field.value = value;
    field.dispatchEvent(new Event('input'));
  }

  function button(label: string): HTMLButtonElement | undefined {
    return [...page.querySelectorAll('button')].find((b) => b.textContent?.trim() === label);
  }

  it('greets an empty chat and labels the composer with the bot', async () => {
    await load([]);

    expect(page.textContent).toContain('Say hello to Scout');
    expect(page.querySelector('label')?.textContent).toContain('Message to Scout');
    expect(page.textContent).toContain('go to your AI provider');
  });

  it('shows who said what, as text', async () => {
    await load([message('1', 'Owner', '<b>hello</b>'), message('2', 'Bot', 'Hi')]);

    const items = [...page.querySelectorAll('li')].map((item) => item.textContent);
    expect(items[0]).toContain('You');
    expect(items[0]).toContain('<b>hello</b>');
    expect(items[1]).toContain('Scout');
    expect(page.querySelector('li b')).toBeNull();
  });

  it('sends a message, clears the composer and shows the reply to come', async () => {
    await load([]);
    type('Is it cheaper?');
    await settle();

    button('Send')!.click();
    await settle();
    expect(page.querySelector('li')?.textContent).toContain('Is it cheaper?');
    expect(page.querySelector('li')?.textContent).toContain('Saving…');
    expect(page.querySelector('textarea')?.value).toBe('');
    const request = server.expectOne({ method: 'POST', url: MESSAGES });
    expect(request.request.body).toEqual({ text: 'Is it cheaper?' });
    request.flush(message('1', 'Owner', 'Is it cheaper?'), { status: 202, statusText: 'Accepted' });
    await settle();
    server.expectOne(MESSAGES).flush({
      items: [message('1', 'Owner', 'Is it cheaper?')],
      more: false,
      reply: { pending: true, reason: null, detail: null, queuedSince: null },
    });
    await settle();

    expect(page.querySelectorAll('li[tutti-chat-message]').length).toBe(2);
    expect(page.textContent).not.toContain('Saving…');
    expect(page.textContent).toContain('Scout is thinking');
  });

  it('keeps the message, and what was written meanwhile, when sending fails', async () => {
    await load([]);
    type('Keep me');
    await settle();

    button('Send')!.click();
    await settle();
    type('and this');
    server
      .expectOne({ method: 'POST', url: MESSAGES })
      .flush(null, { status: 500, statusText: 'No' });
    await settle();

    expect(page.querySelector('textarea')?.value).toBe('Keep me\nand this');
    expect(page.querySelector('li')).toBeNull();
    expect(page.textContent).toContain('Not sent');
  });

  it('refuses more than 4,000 characters', async () => {
    await load([]);
    type('a'.repeat(4001));
    await settle();

    expect(button('Send')!.disabled).toBe(true);
    expect(page.textContent).toContain(
      'Shorten this to 4,000 characters or fewer. It is 4,001 now.',
    );
  });

  it('loads earlier messages before the ones shown', async () => {
    await load([message('2', 'Bot', 'newer')], true);

    button('Show 50 earlier messages')!.click();
    server.expectOne(`${MESSAGES}?before=2`).flush({
      items: [message('1', 'Owner', 'older')],
      more: false,
      reply: { pending: false, reason: null, detail: null, queuedSince: null },
    });
    await settle();

    const items = [...page.querySelectorAll('li')].map((item) => item.textContent);
    expect(items[0]).toContain('older');
    expect(items[1]).toContain('newer');
    expect(button('Show 50 earlier messages')).toBeUndefined();
  });

  it('keeps the messages when an earlier page fails and loads it once on Try again', async () => {
    await load([message('2', 'Bot', 'newer')], true);
    button('Show 50 earlier messages')!.click();
    server.expectOne(`${MESSAGES}?before=2`).flush(null, { status: 500, statusText: 'No' });
    await settle();

    expect(page.textContent).toContain('Earlier messages didn’t load.');
    expect(page.textContent).toContain('newer');

    button('Try again')!.click();
    server.expectOne(`${MESSAGES}?before=2`).flush({
      items: [message('1', 'Owner', 'older')],
      more: false,
      reply: { pending: false, reason: null, detail: null, queuedSince: null },
    });
    await settle();
    const items = [...page.querySelectorAll('li')].map((item) => item.textContent);
    expect(items.length).toBe(2);
    expect(page.textContent).not.toContain('didn’t load');
  });
});
