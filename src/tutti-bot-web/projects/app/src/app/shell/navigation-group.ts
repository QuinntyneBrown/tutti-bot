import { type NavigationLink } from './navigation-link';

export interface NavigationGroup {
  readonly label: string;
  readonly links: readonly NavigationLink[];
}
