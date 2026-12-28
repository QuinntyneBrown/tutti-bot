import { type IconName } from '@tutti/components';

export interface NavigationLink {
  readonly label: string;
  readonly icon: IconName;
  readonly href: string;
  /** The addresses at which the link is the current one. */
  readonly matches: RegExp;
}
