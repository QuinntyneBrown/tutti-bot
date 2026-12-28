// Traces to: L2-041
import { provideHttpClient, httpResource } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApplicationRef } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { loadState } from './load-state';

describe('loadState', () => {
  it('goes from loading to failed, to empty and to content', async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const server = TestBed.inject(HttpTestingController);
    const read = TestBed.runInInjectionContext(() => httpResource<string[]>(() => '/api/things'));
    const state = loadState(read);
    const answer = async (value: string[] | null) => {
      TestBed.tick();
      const request = server.expectOne('/api/things');
      if (value) request.flush(value);
      else request.flush('', { status: 500, statusText: 'Failed' });
      await TestBed.inject(ApplicationRef).whenStable();
      read.reload();
    };
    expect(state().kind).toBe('loading');

    await answer(null);
    await answer([]);
    expect(state()).toEqual({ kind: 'empty' });
    await answer(['one']);

    expect(state()).toEqual({ kind: 'content', value: ['one'] });
  });
});
