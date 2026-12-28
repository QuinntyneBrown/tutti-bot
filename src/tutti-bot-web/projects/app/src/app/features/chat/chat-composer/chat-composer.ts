import { ChangeDetectionStrategy, Component, computed, input, model, output } from '@angular/core';
import { Button, FormField, Icon, InlineMessage, Textarea } from '@tutti/components';

const LONGEST = 4000;
const COUNT = new Intl.NumberFormat('en-GB');

/** Where the owner writes. It emits the text; the page clears it, or keeps it when sending failed. */
@Component({
  selector: 'app-chat-composer',
  templateUrl: './chat-composer.html',
  styleUrl: './chat-composer.scss',
  imports: [Button, FormField, Icon, InlineMessage, Textarea],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChatComposer {
  readonly botName = input.required<string>();
  readonly reachable = input(true);
  readonly saving = input(false);
  readonly notSent = input(false);
  readonly text = model('');
  readonly send = output<string>();

  protected readonly help = computed(() =>
    this.reachable()
      ? 'Up to 4,000 characters. Prompts, including recalled memories, go to your AI provider.'
      : 'You can send again when the host is back.',
  );
  protected readonly error = computed(() =>
    this.text().length > LONGEST
      ? `Shorten this to 4,000 characters or fewer. It is ${COUNT.format(this.text().length)} now.`
      : '',
  );
  protected readonly canSend = computed(
    () => this.text().trim().length > 0 && !this.error() && this.reachable() && !this.saving(),
  );

  protected submit(event: Event): void {
    event.preventDefault();
    if (this.canSend()) this.send.emit(this.text());
  }
}
