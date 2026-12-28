import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { InlineStatus, List, ListItem, Select, type SelectOption } from '@tutti/components';
import { type PolicyRule } from '../policy-rule';

const DECISIONS: readonly SelectOption[] = [{ value: 'Run' }, { value: 'Ask' }];

/** Each kind of action with its choice. Nothing is saved here. */
@Component({
  selector: 'app-policy-list',
  templateUrl: './policy-list.html',
  styleUrl: './policy-list.scss',
  imports: [InlineStatus, List, ListItem, Select],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PolicyList {
  readonly rules = input.required<readonly PolicyRule[]>();
  /** Run, Ask or, for one bot, Default. */
  readonly choices = input.required<Readonly<Record<string, string>>>();
  /** The choices are one bot's, which may follow the default. */
  readonly ofBot = input.required<boolean>();
  readonly readonly = input(false);
  readonly chosen = output<{ kind: string; choice: string }>();

  protected options(rule: PolicyRule): readonly SelectOption[] {
    if (!this.ofBot()) return DECISIONS;
    return [{ value: 'Default', label: `Default (${rule.default.toLowerCase()})` }, ...DECISIONS];
  }
}
