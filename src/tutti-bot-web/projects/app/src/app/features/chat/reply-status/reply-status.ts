import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Alert } from '@tutti/components';
import { type ReplyState } from '../reply-state';

/** Says why a reply waits or will not come. */
@Component({
  selector: 'app-reply-status',
  templateUrl: './reply-status.html',
  styleUrl: './reply-status.scss',
  imports: [Alert],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ReplyStatus {
  readonly reply = input.required<ReplyState>();
}
