import { httpResource } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { type Approval } from './approval';

@Injectable({ providedIn: 'root' })
export class ApprovalsApi {
  /** The requests that wait for the owner, newest first. */
  pending() {
    return httpResource<Approval[]>(() => '/api/approvals');
  }
}
