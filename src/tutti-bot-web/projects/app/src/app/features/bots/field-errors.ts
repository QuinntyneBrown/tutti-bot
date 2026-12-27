/** What the host says is wrong with each field of a refused request. */
export type FieldErrors = Readonly<Record<string, readonly string[]>>;
