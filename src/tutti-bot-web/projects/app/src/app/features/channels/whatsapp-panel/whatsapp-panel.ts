import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Injector,
  afterNextRender,
  computed,
  effect,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import {
  Badge,
  Button,
  Card,
  DescriptionList,
  Fact,
  Form,
  FormField,
  InlineMessage,
  InlineStatus,
  QrCode,
  Spinner,
  StepItem,
  Steps,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { when } from '../../../shared/when';
import { qrModules } from '../qr-modules';
import { type WhatsApp } from '../whatsapp';
import { WhatsAppApi } from '../whatsapp-api';

/** Links WhatsApp to the owner's phone, and shows how the link is. */
@Component({
  selector: 'app-whatsapp-panel',
  templateUrl: './whatsapp-panel.html',
  styleUrl: './whatsapp-panel.scss',
  imports: [
    Badge,
    BoundField,
    Button,
    Card,
    DescriptionList,
    Fact,
    Form,
    FormField,
    InlineMessage,
    InlineStatus,
    QrCode,
    Spinner,
    StepItem,
    Steps,
    TextField,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WhatsAppPanel {
  private readonly api = inject(WhatsAppApi);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  protected readonly connection = inject(HostConnection);

  readonly link = input.required<WhatsApp>();
  /** The link changed, so what the page shows is out of date. */
  readonly changed = output<void>();

  private readonly number = computed(() => this.link().ownerNumber ?? '');
  protected readonly form = form(linkedSignal(() => ({ number: this.number() })));
  protected readonly disconnected = computed(() => {
    const at = this.link().disconnectedAt;
    return at ? when(new Date(at)) : null;
  });
  protected readonly lastMessage = computed(() => {
    const at = this.link().lastMessageAt;
    const said = at ? when(new Date(at)) : 'None yet';
    return said[0].toUpperCase() + said.slice(1);
  });
  protected readonly dropped = computed(() => {
    const { dropped } = this.link();
    if (dropped === 0) return 'None';
    return `${dropped} ${dropped === 1 ? 'message' : 'messages'}, text not stored`;
  });
  protected readonly modules = computed(() => {
    const code = this.link().code;
    return code ? qrModules(code) : [];
  });
  private readonly asking = signal(false);
  protected readonly failed = signal<'' | 'start' | 'save' | 'cancel'>('');

  /** What the card shows. */
  protected readonly view = computed(() => {
    const { code, ended, linked, restartsInSeconds, state } = this.link();
    if (this.asking()) return 'starting';
    if (this.failed() === 'start') return 'failed';
    if (code) return 'code';
    if (state === 'pairing') return 'starting';
    if (linked) return 'linked';
    if (restartsInSeconds !== null) return 'stopped';
    return ended ?? 'form';
  });

  constructor() {
    // The control that had the focus goes with the view it was in.
    let shown = '';
    let focused = false;
    effect(() => {
      const next = this.view();
      const first = shown === '';
      if (next === shown) return;
      shown = next;
      if (first) return;
      const card = this.host.nativeElement.querySelector<HTMLElement>('section')!;
      focused ||= card.contains(document.activeElement);
      afterNextRender(
        () => {
          if (focused && !card.contains(document.activeElement)) card.focus();
          focused = false;
        },
        { injector: this.injector },
      );
    });
  }

  /** Saves the number first, because only the owner's own messages are heard. */
  protected async saveAndPair(): Promise<void> {
    this.failed.set('');
    const saved = await submit(this.form, async () => {
      try {
        await firstValueFrom(this.api.saveNumber(this.form().value().number));
        return undefined;
      } catch (error) {
        const errors = refusedFields(error as HttpErrorResponse, { ownerNumber: this.form.number });
        if (!errors) this.failed.set('save');
        return errors;
      }
    });
    if (saved && !this.failed()) await this.pair();
  }

  protected async pair(): Promise<void> {
    if (this.asking()) return;
    this.failed.set('');
    this.asking.set(true);
    try {
      await firstValueFrom(this.api.pair());
    } catch {
      this.failed.set('start');
    } finally {
      this.changed.emit();
      this.asking.set(false);
    }
  }

  protected async cancel(): Promise<void> {
    this.failed.set('');
    try {
      await firstValueFrom(this.api.unpair());
    } catch {
      this.failed.set('cancel');
    }
    this.changed.emit();
  }
}
