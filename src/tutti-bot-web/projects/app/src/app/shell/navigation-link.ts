export interface NavigationLink {
  readonly label: string;
  readonly href: string;
  /** The addresses at which the link is the current one. */
  readonly matches: RegExp;
}
