export interface Bot {
  readonly id: string;
  readonly name: string;
  readonly purpose: string;
  /** The owner's standing instructions. */
  readonly agentsFile: string;
  readonly status: 'Active' | 'Paused' | 'Deleting';
}
