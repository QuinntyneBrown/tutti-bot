export interface Bot {
  readonly id: string;
  readonly name: string;
  readonly purpose: string;
  readonly status: 'Active' | 'Paused' | 'Deleting';
}
