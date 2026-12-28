import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { Card, CodeBlock, Disclosure, InlineStatus, List, ListItem } from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { PROFILE_STATES } from '../../../shared/profiles/profile-states';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { type ProfileInstruction } from '../profile-instruction';
import { SettingsApi } from '../settings-api';

/** The two restricted agent profiles, their state, and what to add to Tutti for them. */
@Component({
  selector: 'app-profile-panel',
  templateUrl: './profile-panel.html',
  styleUrl: './profile-panel.scss',
  imports: [Card, CodeBlock, Disclosure, InlineStatus, List, ListItem],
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

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.profiles, () => connection.revision('work'));
  }
}
