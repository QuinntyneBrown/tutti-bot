import { effect, untracked } from '@angular/core';

/** Reloads a resource, keeping what it shows, when the revision rises. Call in a constructor. */
export function reloadOnChange(resource: { reload(): boolean }, revision: () => number): void {
  let seen = untracked(revision);
  effect(() => {
    const next = revision();
    if (next === seen) return;
    seen = next;
    untracked(() => resource.reload());
  });
}
