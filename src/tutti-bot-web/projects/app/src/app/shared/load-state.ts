import { type Resource, type Signal, computed } from '@angular/core';

/** What a screen shows of the data it reads: the design system has one pattern for each. */
export type LoadState<Value> =
  | { readonly kind: 'loading' }
  | { readonly kind: 'failed' }
  | { readonly kind: 'empty' }
  | { readonly kind: 'content'; readonly value: Value };

export function loadState<Value>(
  resource: Resource<Value | undefined>,
  isEmpty: (value: Value) => boolean = (value) => Array.isArray(value) && value.length === 0,
): Signal<LoadState<Value>> {
  return computed(() => {
    if (resource.error()) return { kind: 'failed' };
    const value = resource.hasValue() ? resource.value() : undefined;
    if (value === undefined) return { kind: 'loading' };
    return isEmpty(value) ? { kind: 'empty' } : { kind: 'content', value };
  });
}
