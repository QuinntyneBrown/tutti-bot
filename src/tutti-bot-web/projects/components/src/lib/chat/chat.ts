import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';

/**
 * A conversation (design system "Chat"), on a native list:
 * `<ol tutti-chat aria-label="Messages with Pippa"><li tutti-chat-message …></li></ol>`.
 * It is a polite live region, so a reply is announced without moving focus.
 */
@Component({
  selector: 'ol[tutti-chat], ul[tutti-chat]',
  templateUrl: './chat.html',
  styleUrl: './chat.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  encapsulation: ViewEncapsulation.None,
  host: { class: 'chat', 'aria-live': 'polite' },
})
export class Chat {}
