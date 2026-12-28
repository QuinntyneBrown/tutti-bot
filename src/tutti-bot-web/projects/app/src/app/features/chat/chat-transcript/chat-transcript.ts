import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Badge, Button, Card, Chat, ChatMessage, EmptyState } from '@tutti/components';
import { type Message } from '../message';
import { type SavingMessage } from '../saving-message';

/** The messages, oldest first, then the one being saved and the reply to come. Text is only ever bound as text. */
@Component({
  selector: 'app-chat-transcript',
  templateUrl: './chat-transcript.html',
  styleUrl: './chat-transcript.scss',
  imports: [Badge, Button, Card, Chat, ChatMessage, DatePipe, EmptyState],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChatTranscript {
  readonly botName = input.required<string>();
  readonly messages = input.required<readonly Message[]>();
  readonly more = input(false);
  readonly saving = input<SavingMessage | null>(null);
  readonly thinking = input(false);
  readonly earlier = output();

  protected author(message: Message): string {
    return message.sender === 'Owner'
      ? 'You'
      : message.sender === 'Bot'
        ? this.botName()
        : 'Tutti Bot';
  }
}
