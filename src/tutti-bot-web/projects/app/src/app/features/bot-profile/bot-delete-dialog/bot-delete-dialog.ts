import { ChangeDetectionStrategy, Component, inject, input, model, output, signal } from '@angular/core';
import { Button, Dialog, DialogFooter, InlineMessage } from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type Bot } from '../../bots/bot';
import { BotsApi } from '../../bots/bots-api';

@Component({
  selector: 'app-bot-delete-dialog',
  templateUrl: './bot-delete-dialog.html',
  styleUrl: './bot-delete-dialog.scss',
  imports: [Button, Dialog, DialogFooter, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BotDeleteDialog {
  private readonly api = inject(BotsApi);
  protected readonly connection = inject(HostConnection);

  readonly bot = input.required<Bot>();
  readonly open = model(false);
  readonly deleted = output<void>();

  protected readonly deleting = signal(false);
  protected readonly failed = signal(false);

  protected close(): void {
    if (this.deleting()) return;
    this.open.set(false);
    this.failed.set(false);
  }

  protected async confirm(): Promise<void> {
    if (this.deleting()) return;
    this.deleting.set(true);
    this.failed.set(false);
    try {
      await firstValueFrom(this.api.remove(this.bot().id));
      this.deleting.set(false);
      this.open.set(false);
      this.deleted.emit();
    } catch {
      this.deleting.set(false);
      this.failed.set(true);
    }
  }
}
