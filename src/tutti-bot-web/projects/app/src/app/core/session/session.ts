import { Injectable, computed, signal } from '@angular/core';

export const SESSION_STORAGE_KEY = 'tutti-bot-token';

/** The token a sign-in link hands over. The host's cookie is the other half (ADR 0021). */
@Injectable({ providedIn: 'root' })
export class Session {
  private readonly stored = signal(localStorage.getItem(SESSION_STORAGE_KEY));

  readonly token = this.stored.asReadonly();
  readonly signedIn = computed(() => this.stored() !== null);

  adopt(token: string): void {
    localStorage.setItem(SESSION_STORAGE_KEY, token);
    this.stored.set(token);
  }

  end(): void {
    localStorage.removeItem(SESSION_STORAGE_KEY);
    this.stored.set(null);
  }
}
