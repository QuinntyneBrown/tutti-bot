import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import {
  Button,
  Card,
  DescriptionList,
  Fact,
  InlineMessage,
  InlineStatus,
  List,
  ListItem,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { type DiagnosticLogRow } from '../diagnostic-log-row';
import { type HealthResponse } from '../health-response';
import { type LatencyResponse } from '../latency-response';

@Component({
  selector: 'app-health-page',
  templateUrl: './health-page.html',
  styleUrl: './health-page.scss',
  imports: [
    Button,
    Card,
    DescriptionList,
    Fact,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HealthPage {
  private readonly connection = inject(HostConnection);

  protected readonly health = httpResource<HealthResponse>(() => '/api/health');
  protected readonly latency = httpResource<LatencyResponse>(() => '/api/diagnostics/latency');
  protected readonly logs = httpResource<DiagnosticLogRow[]>(() => '/api/diagnostics/logs?limit=25');

  constructor() {
    reloadOnChange(this.health, () => this.connection.revision('health'));
    reloadOnChange(this.latency, () => this.connection.revision('health'));
    reloadOnChange(this.logs, () => this.connection.revision('health'));
  }

  protected formatSeconds(ms: number | null | undefined): string {
    if (ms === null || ms === undefined) return 'No data yet';
    return `${(ms / 1000).toFixed(1)} s`;
  }

  protected refreshAll(): void {
    this.health.reload();
    this.latency.reload();
    this.logs.reload();
  }
}
