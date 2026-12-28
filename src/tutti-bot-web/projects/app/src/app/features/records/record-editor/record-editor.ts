import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { KeyValuePipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import {
  Button,
  Checkbox,
  Dialog,
  DialogFooter,
  FormField,
  InlineMessage,
  Textarea,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { type SharedRecord } from '../shared-record';
import { type RecordPage } from '../record-page';

@Component({
  selector: 'app-record-editor',
  templateUrl: './record-editor.html',
  styleUrl: './record-editor.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    Button,
    Checkbox,
    Dialog,
    DialogFooter,
    FormField,
    InlineMessage,
    Textarea,
    TextField,
    KeyValuePipe,
  ],
})
export class RecordEditor {
  readonly data = input.required<RecordPage>();
  readonly kind = input.required<string>();
  readonly noun = input.required<string>();
  readonly item = input.required<SharedRecord | null>();
  readonly done = output<boolean>();
  private readonly http = inject(HttpClient);
  protected readonly connection = inject(HostConnection);
  protected readonly busy = signal(false);
  protected readonly failure = signal('');
  protected readonly name = linkedSignal(() => this.item()?.name ?? '');
  protected readonly notes = linkedSignal(() => this.item()?.notes ?? '');
  protected readonly category = linkedSignal(() => this.item()?.kind ?? '');
  protected readonly date = linkedSignal(() => this.item()?.date ?? '');
  protected readonly yearly = linkedSignal(() => this.item()?.yearly ?? false);
  protected readonly follow = linkedSignal(() => this.item()?.followUp?.on ?? '');
  protected readonly people = linkedSignal(() => this.item()?.contactIds ?? []);
  protected readonly bots = linkedSignal(
    () =>
      this.item()?.followUp?.botIds ?? (this.data().defaultBot ? [this.data().defaultBot!] : []),
  );

  protected toggle(list: string[], id: string, checked: boolean) {
    return checked ? [...list, id] : list.filter((key) => key !== id);
  }

  protected async save() {
    if (this.busy()) return;
    const kind = this.kind();
    const item = this.item();
    const values = {
      followUpOn: this.follow() || null,
      ...(kind === 'contacts'
        ? { type: 'contact', name: this.name(), notes: this.notes() }
        : kind === 'entities'
          ? { type: 'entity', name: this.name(), kind: this.category() }
          : {
              type: 'event',
              title: this.name(),
              notes: this.notes(),
              date: this.date(),
              yearly: this.yearly(),
              contactIds: this.people(),
            }),
    };
    if (this.follow() && !this.bots().length) {
      this.failure.set('Choose at least one bot for the follow-up.');
      return;
    }
    this.busy.set(true);
    this.failure.set('');
    try {
      const url = '/api/records/' + kind;
      const body = { values, botIds: this.bots(), writtenAt: item?.writtenAt };
      await firstValueFrom(
        item ? this.http.put(url + '/' + item.id, body) : this.http.post(url, body),
      );
      this.done.emit(true);
    } catch (error) {
      const status = error instanceof HttpErrorResponse ? error.status : 0;
      this.failure.set(
        status === 409
          ? 'The record changed. Close and reopen it to review the latest details.'
          : status === 400
            ? 'Check the required fields and the follow-up date.'
            : 'Your entries are still here. Try again.',
      );
    } finally {
      this.busy.set(false);
    }
  }
}
