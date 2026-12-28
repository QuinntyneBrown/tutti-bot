import { HttpClient, httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import {
  Button,
  Card,
  Checkbox,
  Dialog,
  DialogFooter,
  EmptyState,
  FormField,
  InlineMessage,
  InlineStatus,
  List,
  ListItem,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { type MeetingSummary } from '../meeting-summary';

interface BotRow {
  id: string;
  name: string;
}

@Component({
  selector: 'app-meetings-page',
  templateUrl: './meetings-page.html',
  styleUrl: './meetings-page.scss',
  imports: [
    Button,
    Card,
    Checkbox,
    Dialog,
    DialogFooter,
    EmptyState,
    FormField,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
    TextField,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MeetingsPage {
  private readonly http = inject(HttpClient);
  protected readonly router = inject(Router);
  protected readonly connection = inject(HostConnection);

  protected readonly meetings = httpResource<MeetingSummary[]>(() => '/api/meetings');
  protected readonly bots = httpResource<BotRow[]>(() => '/api/bots');
  protected readonly dialogOpen = signal(false);
  protected readonly title = signal('');
  protected readonly selectedBots = signal<string[]>([]);
  protected readonly error = signal<string | null>(null);
  protected readonly busy = signal(false);

  protected readonly canStart = computed(
    () => this.title().trim().length > 0 && this.selectedBots().length >= 2 && !this.busy(),
  );

  constructor() {
    reloadOnChange(this.meetings, () => this.connection.revision('meetings'));
    reloadOnChange(this.bots, () => this.connection.revision('bots'));
  }

  protected openStart(): void {
    this.title.set('');
    this.selectedBots.set([]);
    this.error.set(null);
    this.dialogOpen.set(true);
  }

  protected closeStart(): void {
    this.dialogOpen.set(false);
  }

  protected toggleBot(id: string, checked: boolean): void {
    this.selectedBots.update((current) =>
      checked ? [...new Set([...current, id])] : current.filter((item) => item !== id),
    );
  }

  protected isSelected(id: string): boolean {
    return this.selectedBots().includes(id);
  }

  protected participantNames(meeting: MeetingSummary): string {
    return meeting.participants.map((p) => p.name).join(', ');
  }

  protected toneFor(state: MeetingSummary['state']): 'neutral' | 'warning' | 'success' {
    if (state === 'Done') return 'success';
    if (state === 'Processing') return 'warning';
    return 'neutral';
  }

  protected async startMeeting(): Promise<void> {
    if (!this.canStart()) return;
    this.busy.set(true);
    this.error.set(null);
    try {
      const created = await firstValueFrom(
        this.http.post<MeetingSummary>('/api/meetings', {
          title: this.title().trim(),
          botIds: this.selectedBots(),
        }),
      );
      this.dialogOpen.set(false);
      await this.router.navigate(['/meetings', created.id]);
    } catch {
      this.error.set('Could not start the meeting. Choose a title and at least two bots.');
    } finally {
      this.busy.set(false);
    }
  }
}
