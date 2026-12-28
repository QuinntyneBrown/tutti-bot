import { type IconName } from '@tutti/components';

interface SignInMessage {
  readonly icon: IconName;
  readonly heading: string;
  readonly text: string;
}

/** Why the owner has to sign in, by the fragment of the address. */
export const SIGN_IN_MESSAGES: Readonly<Record<string, SignInMessage>> = {
  used: {
    icon: 'shield-alert',
    heading: 'That link has been used',
    text: 'Each sign-in link works once. Make a new one.',
  },
  late: {
    icon: 'clock',
    heading: 'That link has expired',
    text: 'Sign-in links last 60 seconds. Make a new one.',
  },
  expired: {
    icon: 'clock',
    heading: 'You were signed out',
    text: 'This page wasn’t used for 12 hours. Make a new link in a terminal to carry on.',
  },
  refused: {
    icon: 'shield-alert',
    heading: 'That change was refused',
    text: 'It didn’t come from this app’s own page, so nothing changed. Reload, or make a new sign-in link.',
  },
};

export const SIGN_IN: SignInMessage = {
  icon: 'key-round',
  heading: 'Open Tutti Bot from this computer',
  text: 'You’re not signed in. Run this in a terminal; it opens a link that works once, for 60 seconds.',
};
