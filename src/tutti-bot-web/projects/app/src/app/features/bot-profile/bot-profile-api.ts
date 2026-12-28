import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Bot } from '../bots/bot';
import { type BotEdit } from './bot-edit';

@Injectable({ providedIn: 'root' })
export class BotProfileApi {
  private readonly http = inject(HttpClient);

  save(botId: string, edit: BotEdit) {
    return this.http.put<Bot>(`/api/bots/${encodeURIComponent(botId)}`, edit);
  }
}
