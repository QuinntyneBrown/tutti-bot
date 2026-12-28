import { httpResource } from '@angular/common/http';
import { Injectable, inject, linkedSignal } from '@angular/core';
import { reloadOnChange } from '../../shared/reload-on-change';
import { HostConnection } from '../events/host-connection';
import { type SystemCondition } from './system-condition';

/** The conditions that every screen shows. The last ones read stay while the host does not answer. */
@Injectable({ providedIn: 'root' })
export class SystemStatus {
  private readonly read = httpResource<SystemCondition[]>(() => '/api/status');

  readonly conditions = linkedSignal<SystemCondition[] | undefined, readonly SystemCondition[]>({
    source: () => (this.read.hasValue() ? this.read.value() : undefined),
    computation: (now, before) => now ?? before?.value ?? [],
  }).asReadonly();

  constructor() {
    const connection = inject(HostConnection);
    for (const area of ['health', 'work', 'bots'] as const) {
      reloadOnChange(this.read, () => connection.revision(area));
    }
  }
}
