import { type HttpErrorResponse } from '@angular/common/http';
import { type FieldTree, type ValidationError } from '@angular/forms/signals';
import { type FieldErrors } from './field-errors';

/**
 * Puts what the host says about each field on that field and focuses the first one. Undefined when the host
 * said nothing of a field, so the form says itself that it failed.
 */
export function refusedFields(
  error: HttpErrorResponse,
  fields: Readonly<Record<string, FieldTree<string> | FieldTree<number | null>>>,
): ValidationError.WithFieldTree[] | undefined {
  const said: FieldErrors | undefined = error.status === 400 ? error.error?.errors : undefined;
  if (!said) return undefined;
  const errors = Object.entries(fields).flatMap(([name, fieldTree]) =>
    (said[name] ?? []).map((message) => ({ kind: 'refused', message, fieldTree })),
  );
  if (errors.length === 0) return undefined;
  errors[0].fieldTree().focusBoundControl();
  return errors;
}
