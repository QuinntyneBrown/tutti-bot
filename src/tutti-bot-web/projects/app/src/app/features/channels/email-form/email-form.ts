import { HttpClient, HttpErrorResponse, httpResource } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  linkedSignal,
  signal,
} from '@angular/core';
import { FormField as BoundField, form, submit } from '@angular/forms/signals';
import {
  Badge,
  Button,
  Card,
  Form,
  FormField,
  InlineMessage,
  RadioGroup,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { refusedFields } from '../../../shared/refused-fields';
import { type EmailSettings } from '../email-settings';

@Component({
  selector: 'app-email-form',
  templateUrl: './email-form.html',
  styleUrl: './email-form.scss',
  imports: [Badge, BoundField, Button, Card, Form, FormField, InlineMessage, RadioGroup, TextField],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmailForm {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/settings/email';
  protected readonly settings = httpResource<EmailSettings>(() => this.url);
  protected readonly account = linkedSignal(() => this.settings.value());
  protected readonly channels = [
    { value: 'whatsapp', label: 'WhatsApp' },
    { value: 'email', label: 'Email' },
    { value: 'ui', label: 'This app only' },
  ];
  protected readonly chosen = linkedSignal<string | null>(() => this.account()?.notices ?? 'ui');
  private readonly fields = linkedSignal(() => {
    const account = this.account();
    return {
      server: account?.server ?? '',
      port: String(account?.port ?? 587),
      user: account?.user ?? '',
      password: '',
      ownerAddress: account?.ownerAddress ?? '',
    };
  });
  protected readonly form = form(this.fields);
  protected readonly busy = signal('');
  protected readonly success = signal('');
  protected readonly failure = signal('');
  protected readonly detail = signal('');
  private readonly connection = inject(HostConnection);
  protected readonly disabled = computed(() => !!this.busy() || !this.connection.reachable());
  protected readonly changed = computed(() => {
    const account = this.account();
    const fields = this.fields();
    return (
      !account?.passwordStored ||
      !!fields.password ||
      account.server !== fields.server ||
      String(account.port) !== fields.port ||
      account.user !== fields.user ||
      account.ownerAddress !== fields.ownerAddress
    );
  });

  protected async save(): Promise<void> {
    if (this.disabled()) return;
    this.begin('Saving…');
    try {
      await submit(this.form, async () => {
        const fields = this.fields();
        try {
          const saved = await firstValueFrom(
            this.http.put<EmailSettings>(this.url, {
              ...fields,
              port: /^\d{1,5}$/.test(fields.port) ? Number(fields.port) : 0,
              notices: this.chosen(),
            }),
          );
          this.account.set(saved);
          this.success.set('Email settings saved.');
        } catch (error) {
          const errors = refusedFields(error as HttpErrorResponse, {
            server: this.form.server,
            port: this.form.port,
            user: this.form.user,
            password: this.form.password,
            ownerAddress: this.form.ownerAddress,
          });
          if (!errors) this.report(error, 'Not saved.', 'Your entries are still here. Try again.');
          return errors;
        }
        return undefined;
      });
    } finally {
      this.busy.set('');
    }
  }

  protected async sendTest(): Promise<void> {
    if (this.disabled() || this.changed()) return;
    this.begin('Sending…');
    try {
      await firstValueFrom(this.http.post(this.url + '/test', null));
      this.success.set('Test email sent.');
    } catch (error) {
      this.report(
        error,
        'Delivery could not be confirmed.',
        'Check your inbox before trying again.',
      );
    } finally {
      this.busy.set('');
    }
  }

  private begin(label: string): void {
    this.busy.set(label);
    this.success.set('');
    this.failure.set('');
  }

  private report(error: unknown, title: string, detail: string): void {
    const problem = error instanceof HttpErrorResponse && error.status === 503 ? error.error : null;
    this.failure.set(problem?.title ?? title);
    this.detail.set(problem?.detail ?? detail);
  }
}
