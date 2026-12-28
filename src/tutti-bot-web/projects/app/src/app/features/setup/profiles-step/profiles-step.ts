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
  type InlineStatusTone,
} from '@tutti/components';
import { loadState } from '../../../shared/load-state';
import { type Profile } from '../profile';
import { SetupApi } from '../setup-api';

const STATES: Readonly<
  Record<Profile['state'], { readonly text: string; readonly tone: InlineStatusTone }>
> = {
  Unknown: { text: 'Checked with the first job', tone: 'neutral' },
  Available: { text: 'Available', tone: 'success' },
  Missing: { text: 'Not found', tone: 'danger' },
  Off: { text: 'Research off', tone: 'warning' },
};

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
  protected readonly states = STATES;
  protected readonly missing = computed(
    () => this.profiles.hasValue() && this.profiles.value().some((one) => one.state === 'Missing'),
  );
}
