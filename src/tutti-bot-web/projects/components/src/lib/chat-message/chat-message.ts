import { ChangeDetectionStrategy, Component, booleanAttribute, input } from '@angular/core';
import { Spinner } from '../spinner/spinner';

/**
 * One message of a `tutti-chat`, on a `<li>`: who, when and where from, then the text in a well.
 * `own` puts the owner's messages on the right. `[tuttiChatFlag]` sits in the meta line (an
 * unconfirmed source) and `[tuttiChatStatus]` below the message (saving, not delivered).
 * `list` shows `[tuttiChatList]` content in place of the text and its well.
 * `pending` replaces the message with a spinner and what is being waited for.
 */
@Component({
  selector: 'li[tutti-chat-message]',
  templateUrl: './chat-message.html',
  styleUrl: './chat-message.scss',
  imports: [Spinner],
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'chat__item',
    '[class.chat__item--own]': 'own()',
  },
})
export class ChatMessage {
  readonly author = input<string>('');
  /** A clock time, shown in mono. */
  readonly time = input<string>();
  /** Where it came from, when not this app: "WhatsApp". */
  readonly channel = input<string>();
  /** The message is a list, `[tuttiChatList]`, shown in place of the text. */
  readonly list = input(false, { transform: booleanAttribute });
  readonly own = input(false, { transform: booleanAttribute });
  /** "Saving…": a quiet status under the message. */
  readonly status = input<string>();
  /** "Pippa is thinking": shows instead of a message. */
  readonly pending = input<string>();
}
