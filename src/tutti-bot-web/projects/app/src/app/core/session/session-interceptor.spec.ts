// Traces to: L2-059 (every API call carries the session, and a refused one asks for sign-in)
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Session } from './session';
import { sessionInterceptor } from './session-interceptor';

describe('sessionInterceptor', () => {
  let http: HttpClient;
  let server: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([sessionInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    http = TestBed.inject(HttpClient);
    server = TestBed.inject(HttpTestingController);
    TestBed.inject(Session).adopt('secret');
  });

  afterEach(() => localStorage.clear());

  it('adds the token header to API calls only', () => {
    http.get('/api/bots').subscribe();
    http.get('/elsewhere').subscribe();

    expect(server.expectOne('/api/bots').request.headers.get('X-Tutti-Bot-Token')).toBe('secret');
    expect(server.expectOne('/elsewhere').request.headers.has('X-Tutti-Bot-Token')).toBe(false);
  });

  it('ends the session and opens sign-in when the host refuses it', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    http.get('/api/bots').subscribe({ error: () => undefined });

    server.expectOne('/api/bots').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(TestBed.inject(Session).signedIn()).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/sign-in'], { fragment: 'expired' });
  });

  it('ends the session and preserves the current route when the host refuses it', async () => {
    const router = TestBed.inject(Router);
    vi.spyOn(router, 'url', 'get').mockReturnValue('/policy');
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    http.get('/api/bots').subscribe({ error: () => undefined });

    server.expectOne('/api/bots').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(TestBed.inject(Session).signedIn()).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/sign-in'], {
      fragment: 'expired',
      queryParams: { returnUrl: '/policy' },
    });
  });

  it('says that a change was refused, and keeps the session', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    http.post('/api/bots', {}).subscribe({ error: () => undefined });

    server.expectOne('/api/bots').flush(null, { status: 403, statusText: 'Forbidden' });

    expect(TestBed.inject(Session).signedIn()).toBe(true);
    expect(navigate).toHaveBeenCalledWith(['/sign-in'], { fragment: 'refused' });
  });
});
