import { type InlineStatusTone } from '@tutti/components';
import { type Profile } from './profile';

/** How each state of a profile is said. */
export const PROFILE_STATES: Readonly<
  Record<Profile['state'], { readonly text: string; readonly tone: InlineStatusTone }>
> = {
  Unknown: { text: 'Checked with the first job', tone: 'neutral' },
  Available: { text: 'Available', tone: 'success' },
  Missing: { text: 'Not found', tone: 'danger' },
  Off: { text: 'Research off', tone: 'warning' },
};
