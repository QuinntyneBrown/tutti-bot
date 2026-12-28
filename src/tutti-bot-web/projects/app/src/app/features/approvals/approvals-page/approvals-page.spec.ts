// Traces to: L2-042
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { type Approval } from '../approval';
import { ApprovalsPage } from './approvals-page';

const REQUEST: Approval = {
  id: 'r1',
  actionId: 'a1',
  botId: 'b1',
  bot: 'Pippa',
  kind: 'email.send',
  title: 'Send an email: Renewal',
  reason: 'The insurance ends.',
  values: {
    to: 'a@x.example',
    subject: 'Renewal',
    body: 'Hello,\n<b>please</b>',
    copies: ['b', 'c'],
    price: { amount: 5 },
  },
  current: null,
  files: [{ name: 'quote.pdf', size: 184_000 }],
  digest: 'd1',
  state: 'Pending',
  expiresAt: new Date(Date.now() + 3_600_000).toISOString(),
  untrusted: false,
  unclearAt: null,
};

describe('ApprovalsPage', () => {
  let fixture: ComponentFixture<ApprovalsPage>;
  let server: HttpTestingController;
  let page: HTMLElement;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    server = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ApprovalsPage);
    fixture.autoDetectChanges();
    page = fixture.nativeElement;
    await settle();
  });

  async function settle(): Promise<void> {
    TestBed.tick();
    await new Promise((resolve) => setTimeout(resolve));
    TestBed.tick();
  }

  async function answer(approvals: Approval[]): Promise<void> {
    server.expectOne('/api/approvals').flush(approvals);
    await settle();
  }

  it('shows every value and file of a request as text', async () => {
    await answer([REQUEST]);

    const facts = [...page.querySelectorAll('dd')].map((value) => value.textContent!.trim());
    expect(facts).toContain('a@x.example');
    expect(facts).toContain('Hello,\n<b>please</b>');
    expect(facts).toContain('b\nc');
    expect(facts).toContain('{\n  "amount": 5\n}');
    expect(facts).toContain('quote.pdf · 184 KB');
    expect(page.textContent).toContain('1 waiting');
    expect(page.textContent).not.toContain('Asked because of outside text');
  });

  it('shows the request in the address, else the first', async () => {
    await answer([
      REQUEST,
      {
        ...REQUEST,
        id: 'r2',
        kind: 'future.kind',
        title: 'future.kind',
        values: {},
        untrusted: true,
      },
    ]);
    expect(page.querySelector('h2')?.textContent).toBe('Send an email: Renewal');

    fixture.componentRef.setInput('id', 'r2');
    await settle();

    expect(page.querySelector('h2')?.textContent).toBe('future.kind');
    expect(page.querySelector('[aria-current="true"]')?.textContent).toContain('future.kind');
    expect(page.textContent).toContain('Asked because of outside text');
  });

  it('says when nothing waits', async () => {
    await answer([]);

    expect(page.textContent).toContain('Nothing needs you');
  });

  it('offers to try again when the requests cannot load', async () => {
    server.expectOne('/api/approvals').flush(null, { status: 500, statusText: 'Error' });
    await settle();
    expect(page.querySelector('[role="alert"]')?.textContent).toContain('didn’t load');

    page.querySelector('button')!.click();
    await settle();
    await answer([REQUEST]);

    expect(page.textContent).toContain('a@x.example');
  });
});
