/** Something that holds until it is put right. */
export interface SystemCondition {
  readonly kind: string;
  readonly tone: 'Info' | 'Warning' | 'Danger';
  readonly text: string;
  readonly action: string | null;
  /** The screen that the action opens. */
  readonly link: string | null;
}
