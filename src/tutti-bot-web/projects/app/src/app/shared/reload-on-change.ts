import { type Resource, effect, untracked } from '@angular/core';

/** Reloads a resource, keeping what it shows, when the revision rises. Call in a constructor. */
export function reloadOnChange(
  resource: Resource<unknown> & { reload(): boolean },
  revision: () => number,
): void {
  let seen = untracked(revision);
  effect(() => {
    const next = revision();
    // A resource refuses to reload during its first read, whose answer may be older than the change.
    if (next === seen || resource.status() === 'loading') return;
    seen = next;
    untracked(() => resource.reload());
  });
}
