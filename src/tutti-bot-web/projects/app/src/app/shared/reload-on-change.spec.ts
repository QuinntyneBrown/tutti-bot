// Traces to: L2-013
import { provideHttpClient, httpResource } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { reloadOnChange } from './reload-on-change';

describe('reloadOnChange', () => {
  it('reads again after the first read, and after a later one, when a change came during it', async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const server = TestBed.inject(HttpTestingController);
    const revision = signal(0);
    const resource = TestBed.runInInjectionContext(() => {
      const read = httpResource<string>(() => '/api/thing');
      reloadOnChange(read, revision);
      return read;
    });
    const settle = async () => {
      TestBed.tick();
      await new Promise((resolve) => setTimeout(resolve));
      TestBed.tick();
    };
    await settle();
    const first = server.expectOne('/api/thing');

    revision.set(1);
    await settle();
    first.flush('old');
    await settle();
    const second = server.expectOne('/api/thing');

    revision.set(2);
    await settle();
    second.flush('new');
    await settle();
    server.expectOne('/api/thing').flush('newest');
    await settle();

    expect(resource.value()).toBe('newest');
    server.verify();
  });
});
