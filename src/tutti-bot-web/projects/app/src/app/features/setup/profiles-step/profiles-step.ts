import { ChangeDetectionStrategy, Component, computed, inject, output } from '@angular/core';
import {
  Alert,
  InlineStatus,
  Button,
  FormActions,
  Icon,
  InlineMessage,
  List,
  ListItem,
  Skeleton,
  Spinner,
} from '@tutti/components';
import { loadState } from '../../../shared/load-state';
import { PROFILE_STATES } from '../../../shared/profiles/profile-states';
import { SetupApi } from '../setup-api';

/** Asks for the two restricted agent profiles in Tutti. Setup goes on without them. */
@Component({
  selector: 'app-profiles-step',
  templateUrl: './profiles-step.html',
  styleUrl: './profiles-step.scss',
  imports: [
    Alert,
    InlineStatus,
    Button,
    FormActions,
    Icon,
    InlineMessage,
    List,
    ListItem,
    Skeleton,
    Spinner,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfilesStep {
  readonly finished = output<void>();

  protected readonly profiles = inject(SetupApi).profiles();
  protected readonly state = loadState(this.profiles);
  protected readonly states = PROFILE_STATES;
  protected readonly missing = computed(
    () => this.profiles.hasValue() && this.profiles.value().some((one) => one.state === 'Missing'),
  );
}
