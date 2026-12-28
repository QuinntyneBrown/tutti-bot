import { httpResource } from '@angular/common/http';
import { Injectable, effect, inject, untracked } from '@angular/core';
import { Router } from '@angular/router';
import { ToastService, type ToastOptions } from '@tutti/components';
import { HostConnection } from '../core/events/host-connection';
import { reloadOnChange } from '../shared/reload-on-change';
import { type LatestReply } from './latest-reply';

const TONES = { Succeeded: 'success', Failed: 'danger', Cancelled: 'info' } as const;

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
    this.toasts.show({
      ...words(reply),
      action: 'Open chat',
      onAction: () => void this.router.navigateByUrl(chat),
    });
  }
}

function words({ bot, text, job }: LatestReply): Pick<ToastOptions, 'title' | 'text' | 'tone'> {
  return job
    ? {
        tone: TONES[job.status],
        title: `Job ${job.status.toLowerCase()}`,
        text: `${job.title} · posted to your chat with ${bot}`,
      }
    : { title: `New reply from ${bot}`, text };
}
