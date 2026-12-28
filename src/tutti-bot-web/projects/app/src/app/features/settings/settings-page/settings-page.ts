import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import {
  Alert,
  Button,
  Card,
  DescriptionList,
  Fact,
  InlineStatus,
  Skeleton,
  type InlineStatusTone,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { loadState } from '../../../shared/load-state';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { DefaultBot } from '../default-bot/default-bot';
import { ProfilePanel } from '../profile-panel/profile-panel';
import { type Settings } from '../settings';
import { SettingsApi } from '../settings-api';

const ENGINE_STATES: Readonly<
  Record<Settings['engine']['state'], { readonly text: string; readonly tone: InlineStatusTone }>
> = {
  Unknown: { text: 'Not checked yet', tone: 'neutral' },
  Connected: { text: 'Connected', tone: 'success' },
  Unreachable: { text: 'Not answering', tone: 'warning' },
  TokenRejected: { text: 'Token rejected', tone: 'danger' },
  NotConfigured: { text: 'Not set up', tone: 'warning' },
  CertificateNotTrusted: { text: 'Certificate not trusted', tone: 'danger' },
};

@Component({
  selector: 'app-settings-page',
  templateUrl: './settings-page.html',
  styleUrl: './settings-page.scss',
  imports: [
    Alert,
    Button,
    Card,
    DatePipe,
    DefaultBot,
    DescriptionList,
    Fact,
    InlineStatus,
    ProfilePanel,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SettingsPage {
  protected readonly settings = inject(SettingsApi).settings();
  protected readonly state = loadState(this.settings);
  protected readonly engineStates = ENGINE_STATES;

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.settings, () => connection.revision('health'));
  }
}
