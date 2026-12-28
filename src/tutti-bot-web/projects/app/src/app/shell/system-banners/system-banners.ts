import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Banner, type FeedbackTone } from '@tutti/components';
import { type SystemCondition } from '../../core/status/system-condition';
import { SystemStatus } from '../../core/status/system-status';

const TONES: Readonly<Record<SystemCondition['tone'], FeedbackTone>> = {
  Info: 'info',
  Warning: 'warning',
  Danger: 'danger',
};

/** One banner for each condition of the system, each with the way to put it right. */
@Component({
  selector: 'app-system-banners',
  templateUrl: './system-banners.html',
  styleUrl: './system-banners.scss',
  imports: [Banner],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SystemBanners {
  private readonly router = inject(Router);
  protected readonly conditions = inject(SystemStatus).conditions;
  protected readonly tones = TONES;

  protected open(link: string | null): void {
    if (link) void this.router.navigateByUrl(link);
  }
}
