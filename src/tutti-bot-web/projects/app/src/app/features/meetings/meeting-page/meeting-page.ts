import { HttpClient, httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  Button,
  Card,
  FormField,
  InlineMessage,
  InlineStatus,
  List,
  ListItem,
  TextField,
} from '@tutti/components';
import { firstValueFrom, map } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { type MeetingDetail } from '../meeting-detail';

@Component({
  selector: 'app-meeting-page',
  templateUrl: './meeting-page.html',
  styleUrl: './meeting-page.scss',
  imports: [
    Button,
    Card,
    FormField,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
    RouterLink,
    TextField,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MeetingPage {
  private readonly http = inject(HttpClient);
  private readonly route = inject(ActivatedRoute);
  protected readonly connection = inject(HostConnection);

  private readonly id = toSignal(this.route.paramMap.pipe(map((params) => params.get('id') ?? '')), {
    initialValue: '',
  });

  protected readonly meeting = httpResource<MeetingDetail>(() =>
    this.id() ? `/api/meetings/${this.id()}` : undefined,
  );

  protected readonly draft = signal('');
  protected readonly busy = signal(false);
  protected readonly actionError = signal<string | null>(null);

  constructor() {
    reloadOnChange(this.meeting, () => this.connection.revision('meetings'));
  }

  protected async sendMessage(): Promise<void> {
    const text = this.draft().trim();
    if (!text || this.busy()) return;
    this.busy.set(true);
    this.actionError.set(null);
    try {
      await firstValueFrom(this.http.post(`/api/meetings/${this.id()}/messages`, { text }));
      this.draft.set('');
      this.meeting.reload();
    } catch {
      this.actionError.set('Could not send message.');
    } finally {
      this.busy.set(false);
    }
  }

  protected async endMeeting(): Promise<void> {
    if (this.busy()) return;
    this.busy.set(true);
    this.actionError.set(null);
    try {
      await firstValueFrom(this.http.post(`/api/meetings/${this.id()}/end`, {}));
      this.meeting.reload();
    } catch {
      this.actionError.set('Could not end meeting.');
    } finally {
      this.busy.set(false);
    }
  }
}
