import { formatDate } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  LOCALE_ID,
  computed,
  inject,
  input,
  signal,
} from '@angular/core';
import {
  Button,
  Card,
  CodeBlock,
  Disclosure,
  InlineStatus,
  List,
  ListItem,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { type Profile } from '../../../shared/profiles/profile';
import { PROFILE_STATES } from '../../../shared/profiles/profile-states';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { type ProfileInstruction } from '../profile-instruction';
import { ContainmentDialog } from '../containment-dialog/containment-dialog';
import { SettingsApi } from '../settings-api';

/** The two restricted agent profiles, their state, and what to add to Tutti for them. */
@Component({
  selector: 'app-profile-panel',
  templateUrl: './profile-panel.html',
  styleUrl: './profile-panel.scss',
  imports: [Button, Card, ContainmentDialog, CodeBlock, Disclosure, InlineStatus, List, ListItem],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfilePanel {
  readonly instructions = input.required<readonly ProfileInstruction[]>();

  protected readonly profiles = inject(SettingsApi).profiles();
  protected readonly shown = computed(() =>
    this.profiles.hasValue() ? this.profiles.value() : [],
  );
  protected readonly missing = computed(() => this.shown().some((one) => one.state === 'Missing'));
  protected readonly states = PROFILE_STATES;
  protected readonly recording = signal(false);
  private readonly locale = inject(LOCALE_ID);

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.profiles, () => connection.revision('work'));
    reloadOnChange(this.profiles, () => connection.revision('health'));
  }

  protected meta({ purpose, checkedCli, checkedOn }: Profile): string {
    return checkedOn
      ? `Containment check with ${checkedCli} recorded ${formatDate(checkedOn, 'd MMMM y, HH:mm', this.locale)}`
      : purpose;
  }
}
