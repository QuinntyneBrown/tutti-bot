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

  /** `place` is where it stands in the list, from 1. */
  edit(botId: string, goalId: string, goal: GoalFields, place: number) {
    return this.http.put<Goal>(`${address(botId)}/${goalId}`, { ...goal, place });
  }

  delete(botId: string, goalId: string) {
    return this.http.delete<void>(`${address(botId)}/${goalId}`);
  }
}
