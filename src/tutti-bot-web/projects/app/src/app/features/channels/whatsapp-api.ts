import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type WhatsApp } from './whatsapp';

@Injectable({ providedIn: 'root' })
export class WhatsAppApi {
  private readonly http = inject(HttpClient);

  link() {
    return httpResource<WhatsApp>(() => '/api/whatsapp');
  }

  saveNumber(ownerNumber: string) {
    return this.http.put<WhatsApp>('/api/settings/whatsapp', { ownerNumber });
  }

  /** Unlinks what is linked, and asks for a code. */
  pair() {
    return this.http.post('/api/whatsapp/pair', null);
  }

  unpair() {
    return this.http.post('/api/whatsapp/unpair', null);
  }
}
