import { type Routes } from '@angular/router';
import { sessionGuard } from './core/session/session-guard';
import { actionLogRoutes } from './features/action-log/action-log.routes';
import { approvalsRoutes } from './features/approvals/approvals.routes';
import { botProfileRoutes } from './features/bot-profile/bot-profile.routes';
import { botsRoutes } from './features/bots/bots.routes';
import { channelsRoutes } from './features/channels/channels.routes';
import { chatRoutes } from './features/chat/chat.routes';
import { goalsRoutes } from './features/goals/goals.routes';
import { healthRoutes } from './features/health/health.routes';
import { jobsRoutes } from './features/jobs/jobs.routes';
import { limitsRoutes } from './features/limits/limits.routes';
import { meetingsRoutes } from './features/meetings/meetings.routes';
import { memoriesRoutes } from './features/memories/memories.routes';
import { notFoundRoutes } from './features/not-found/not-found.routes';
import { policyRoutes } from './features/policy/policy.routes';
import { recordsRoutes } from './features/records/records.routes';
import { settingsRoutes } from './features/settings/settings.routes';
import { setupRoutes } from './features/setup/setup.routes';
import { signInRoutes } from './features/sign-in/sign-in.routes';
import { watchlistRoutes } from './features/watchlist/watchlist.routes';

/** Each feature owns its routes file, so adding to a feature leaves this one alone. */
export const routes: Routes = [
  ...signInRoutes,
  ...setupRoutes,
  {
    path: '',
    canActivate: [sessionGuard],
    loadComponent: () => import('./shell/shell').then((m) => m.Shell),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'bots' },
      ...botsRoutes,
      ...botProfileRoutes,
      ...goalsRoutes,
      ...limitsRoutes,
      ...chatRoutes,
      ...meetingsRoutes,
      ...approvalsRoutes,
      ...jobsRoutes,
      ...actionLogRoutes,
      ...memoriesRoutes,
      ...watchlistRoutes,
      ...recordsRoutes,
      ...channelsRoutes,
      ...policyRoutes,
      ...settingsRoutes,
      ...healthRoutes,
      ...notFoundRoutes,
    ],
  },
];
