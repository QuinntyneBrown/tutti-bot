// Traces to: L2-059 (the session of the signed-in owner)
import { TestBed } from '@angular/core/testing';
import { Session, SESSION_STORAGE_KEY } from './session';

describe('Session', () => {
  afterEach(() => localStorage.clear());

  it('keeps the token of a sign-in link across reloads', () => {
    TestBed.inject(Session).adopt('secret');

    TestBed.resetTestingModule();

    expect(TestBed.inject(Session).token()).toBe('secret');
  });

  it('forgets the token when it ends', () => {
    const session = TestBed.inject(Session);
    session.adopt('secret');

    session.end();

    expect(session.signedIn()).toBe(false);
    expect(localStorage.getItem(SESSION_STORAGE_KEY)).toBeNull();
  });
});
