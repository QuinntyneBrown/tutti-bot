import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { type Observable } from 'rxjs';
import { type Approval } from './approval';

@Injectable({ providedIn: 'root' })
export class ApprovalsApi {
  private readonly http = inject(HttpClient);

  /** The requests that wait for the owner, newest first, then those with an unclear outcome and the expired ones of the last days. */
  list() {
    return httpResource<Approval[]>(() => '/api/approvals');
  }

  /** Approves exactly the content the digest of `approval` stands for. */
  approve(approval: Approval): Observable<Approval> {
    const { id, digest } = approval;
    return this.http.post<Approval>(`/api/approvals/${id}/approve`, { digest });
  }

  /** Makes a new request with the same content after an unclear outcome, or gives the one already made. */
  tryAgain(approval: Approval): Observable<Approval> {
    return this.http.post<Approval>(`/api/actions/${approval.actionId}/retry`, {});
  }

  decline(approval: Approval): Observable<Approval> {
    return this.http.post<Approval>(`/api/approvals/${approval.id}/decline`, {});
  }
}
