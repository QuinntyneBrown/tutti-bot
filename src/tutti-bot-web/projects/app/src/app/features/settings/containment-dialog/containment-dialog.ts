import { ChangeDetectionStrategy, Component, inject, model, signal } from '@angular/core';
import {
  Checkbox,
  Dialog,
  DialogFooter,
  Button,
  FormField,
  InlineMessage,
  Select,
  type SelectOption,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { SettingsApi } from '../settings-api';
import { type ContainmentCheck } from './containment-check';

const CLIS: readonly SelectOption[] = [{ value: 'Claude Code' }, { value: 'Codex CLI' }];

/** What the owner has to see, in the words of the check. */
const CHECKS: readonly ContainmentCheck[] = [
  { name: 'shellFails', text: 'A shell command fails' },
  { name: 'filesFail', text: 'Reading a file outside the job fails' },
  { name: 'toolsUnavailable', text: 'Connectors and tool servers are unavailable' },
  { name: 'outputWritten', text: 'The output file can be written' },
];

/** The owner records that the research profile held in their own test. */
@Component({
  selector: 'app-containment-dialog',
  templateUrl: './containment-dialog.html',
  styleUrl: './containment-dialog.scss',
  imports: [Button, Checkbox, Dialog, DialogFooter, FormField, InlineMessage, Select],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ContainmentDialog {
  private readonly api = inject(SettingsApi);
  protected readonly connection = inject(HostConnection);

  readonly open = model(false);

  protected readonly clis = CLIS;
  protected readonly checks = CHECKS;
  protected readonly cli = signal(CLIS[0].value);
  protected readonly passed = signal<ReadonlySet<string>>(new Set());
  protected readonly busy = signal(false);
  protected readonly problem = signal<'incomplete' | 'failed' | null>(null);

  protected tick(name: string, on: boolean): void {
    const next = new Set(this.passed());
    if (on) next.add(name);
    else next.delete(name);
    this.passed.set(next);
  }

  /** The next opening starts with nothing ticked. */
  protected close(): void {
    this.open.set(false);
    this.passed.set(new Set());
    this.problem.set(null);
  }

  protected async record(): Promise<void> {
    if (this.busy()) return;
    const ticked = this.passed();
    if (ticked.size < CHECKS.length) {
      this.problem.set('incomplete');
      return;
    }
    this.problem.set(null);
    this.busy.set(true);
    try {
      await firstValueFrom(
        this.api.recordContainment(
          this.cli(),
          CHECKS.map((check) => check.name),
        ),
      );
      this.close();
    } catch {
      this.problem.set('failed');
    } finally {
      this.busy.set(false);
    }
  }
}
