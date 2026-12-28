import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Button, FormActions, InlineMessage } from '@tutti/components';
import { type Bot } from '../../bots/bot';

@Component({
  selector: 'app-done-step',
  templateUrl: './done-step.html',
  styleUrl: './done-step.scss',
  imports: [Button, FormActions, InlineMessage, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DoneStep {
  readonly bot = input.required<Bot>();
  /** The first bot is the default one (ADR 0023). */
  readonly isDefault = input(true);
}
