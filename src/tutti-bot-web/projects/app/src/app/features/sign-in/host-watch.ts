import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, catchError, exhaustMap, map, merge, of, timeout, timer } from 'rxjs';

const EVERY_MS = 4_000;

/** Whether the host answers, for a screen without a session, which has no event stream. */
@Injectable()
export class HostWatch {
  private readonly http = inject(HttpClient);
  private readonly again = new Subject<void>();
  private readonly answering = signal(true);

  readonly reachable = this.answering.asReadonly();

  constructor() {
    merge(timer(0, EVERY_MS), this.again)
      .pipe(
        exhaustMap(() =>
          this.http.head('/sign-in').pipe(
            timeout(EVERY_MS),
            map(() => true),
            // An error status is an answer too.
            catchError((error: unknown) =>
              of(error instanceof HttpErrorResponse && error.status > 0),
            ),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((answered) => this.answering.set(answered));
  }

  ask(): void {
    this.again.next();
  }
}
