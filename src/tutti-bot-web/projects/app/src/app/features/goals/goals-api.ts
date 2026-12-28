import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Goal } from './goal';
import { type GoalFields } from './goal-fields';

const address = (botId: string) => `/api/bots/${encodeURIComponent(botId)}/goals`;

@Injectable({ providedIn: 'root' })
export class GoalsApi {
  private readonly http = inject(HttpClient);

  list(botId: () => string) {
    return httpResource<Goal[]>(() => address(botId()));
  }

  add(botId: string, goal: GoalFields) {
    return this.http.post<Goal>(address(botId), goal);
  }
}
