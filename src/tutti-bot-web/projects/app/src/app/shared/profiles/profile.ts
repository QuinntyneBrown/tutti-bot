/** One of the two restricted agent profiles that the owner makes in Tutti. */
export interface Profile {
  readonly name: string;
  readonly purpose: string;
  readonly state: 'Unknown' | 'Available' | 'Missing' | 'Off';
}
