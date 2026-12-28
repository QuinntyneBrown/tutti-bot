import { httpResource } from '@angular/common/http';
import { Injectable, effect, inject, untracked } from '@angular/core';
import { Router } from '@angular/router';
import { ToastService, type ToastOptions } from '@tutti/components';
import { HostConnection } from '../core/events/host-connection';
import { reloadOnChange } from '../shared/reload-on-change';
import { type LatestReply } from './latest-reply';

const TONES = { Succeeded: 'success', Failed: 'danger', Cancelled: 'info' } as const;

/** What a notice of the host is announced as. Without an address it opens the chat, like a reply. */
type Notice = Partial<Pick<ToastOptions, 'title' | 'tone' | 'action'>> & { address?: string };

const NOTICES: Record<NonNullable<LatestReply['notice']>, Notice> = {
  StalledJob: {
    tone: 'warning',
    title: 'A job looks stalled',
    action: 'See job',
    address: '/jobs',
  },
  UnclearOutcome: {
    tone: 'danger',
    title: 'Outcome unclear',
    action: 'Review',
    address: '/approvals',
  },
  DailyLimit: { tone: 'warning', title: 'Daily limit reached' },
  Plain: { tone: 'warning' },
};

/** Announces a bot's new reply on every screen but its own chat, without moving the focus. */
@Injectable()
export class NewReplies {
  private readonly router = inject(Router);
  private readonly toasts = inject(ToastService);
  private readonly latest = httpResource<LatestReply | null>(() => '/api/replies/latest');
  /** The last reply that was read; undefined before the first read, which is not news. */
  private seen: string | null | undefined;

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.latest, () => connection.revision('messages'));
    effect(() => {
      if (!this.latest.hasValue()) return;
      const reply = this.latest.value();
      untracked(() => this.announce(reply));
    });
  }

  private announce(reply: LatestReply | null): void {
    const before = this.seen;
    this.seen = reply?.id ?? null;
    if (before === undefined || !reply || reply.id === before) return;
    const chat = `/bots/${reply.botId}/chat`;
    if (this.router.url.split(/[?#]/)[0] === chat) return;
    const about: Notice = NOTICES[reply.notice ?? 'Plain'];
    this.toasts.show({
      ...words(reply),
      action: about.action ?? 'Open chat',
      onAction: () => void this.router.navigateByUrl(about.address ?? chat),
    });
  }
}

function words({
  bot,
  text,
  notice,
  job,
}: LatestReply): Pick<ToastOptions, 'title' | 'text' | 'tone'> {
  if (notice) {
    const { title = `A notice from ${bot}`, tone } = NOTICES[notice];
    return { title, tone, text };
  }
  return job
    ? {
        tone: TONES[job.status],
        title: `Job ${job.status.toLowerCase()}`,
        text: `${job.title} · posted to your chat with ${bot}`,
      }
    : { title: `New reply from ${bot}`, text };
}
