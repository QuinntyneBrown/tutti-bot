import { EmailForm } from '../email-form/email-form';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Button, Card, InlineMessage, Skeleton } from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { WhatsAppApi } from '../whatsapp-api';
import { WhatsAppPanel } from '../whatsapp-panel/whatsapp-panel';

/** How the bots reach the owner outside this app. */
@Component({
  selector: 'app-channels-page',
  templateUrl: './channels-page.html',
  styleUrl: './channels-page.scss',
  imports: [Button, Card, InlineMessage, Skeleton, EmailForm, WhatsAppPanel],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChannelsPage {
  protected readonly link = inject(WhatsAppApi).link();

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(
      this.link,
      () =>
        connection.revision('health') +
        connection.revision('messages') +
        connection.revision('approvals') +
        connection.revision('bots'),
    );
  }
}
