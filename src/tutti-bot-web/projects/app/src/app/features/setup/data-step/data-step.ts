import { ChangeDetectionStrategy, Component, inject, output, signal } from '@angular/core';
import { Button, Checkbox, Form, FormActions, InlineMessage } from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { SetupApi } from '../setup-api';

/** States what leaves the computer and has the owner say that they know it. */
@Component({
  selector: 'app-data-step',
  templateUrl: './data-step.html',
  styleUrl: './data-step.scss',
  imports: [Button, Checkbox, Form, FormActions, InlineMessage],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DataStep {
  private readonly api = inject(SetupApi);

  readonly finished = output<void>();

  protected readonly understood = signal(false);
  protected readonly refused = signal(false);
  protected readonly failed = signal(false);
  protected readonly saving = signal(false);

  protected async acknowledge(): Promise<void> {
    this.refused.set(!this.understood());
    this.failed.set(false);
    if (this.refused() || this.saving()) return;
    this.saving.set(true);
    try {
      await firstValueFrom(this.api.acknowledge());
      this.finished.emit();
    } catch {
      this.failed.set(true);
    } finally {
      this.saving.set(false);
    }
  }
}
