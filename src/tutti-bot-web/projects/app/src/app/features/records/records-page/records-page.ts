import { HttpClient, httpResource } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  linkedSignal,
  signal,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import {
  Button,
  Card,
  DescriptionList,
  Dialog,
  DialogFooter,
  Drawer,
  DrawerFooter,
  EmptyState,
  Fact,
  FormField,
  InlineMessage,
  InlineStatus,
  List,
  ListItem,
  Tabs,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { when } from '../../../shared/when';
import { RecordEditor } from '../record-editor/record-editor';
import { type SharedRecord } from '../shared-record';
import { type RecordPage } from '../record-page';

@Component({
  selector: 'app-records-page',
  templateUrl: './records-page.html',
  styleUrl: './records-page.scss',
  imports: [
    Button,
    Card,
    DescriptionList,
    Dialog,
    DialogFooter,
    Drawer,
    DrawerFooter,
    EmptyState,
    Fact,
    FormField,
    InlineMessage,
    InlineStatus,
    List,
    ListItem,
    Tabs,
    TextField,
    RecordEditor,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RecordsPage {
  private readonly params = toSignal(inject(ActivatedRoute).paramMap);
  private readonly http = inject(HttpClient);
  protected readonly router = inject(Router);
  protected readonly connection = inject(HostConnection);
  protected readonly tabs = [
    { id: 'contacts', label: 'Contacts', noun: 'contact' },
    { id: 'entities', label: 'Entities', noun: 'entity' },
    { id: 'life-events', label: 'Life events', noun: 'life event' },
  ];
  protected readonly tab = computed(
    () => this.tabs.find((t) => t.id === this.params()?.get('kind')) ?? this.tabs[0],
  );
  protected readonly query = signal('');
  protected readonly offset = linkedSignal(() => {
    this.tab();
    this.query();
    return 0;
  });
  protected readonly page = httpResource<RecordPage>(() => ({
    url: '/api/records/' + this.tab().id,
    params: { search: this.query(), offset: this.offset() },
  }));
  protected readonly selected = signal<SharedRecord | null>(null);
  protected readonly events = httpResource<{
    rows: { id: string; date: string; title: string }[];
    remaining: number;
  }>(() => {
    const item = this.selected();
    return item && this.tab().id === 'contacts'
      ? '/api/records/contacts/' + item.id + '/events'
      : undefined;
  });
  protected readonly mode = signal<'closed' | 'detail' | 'edit' | 'delete'>('closed');
  protected readonly busy = signal(false);
  protected readonly error = signal('');
  protected whenDate(value: string) {
    return when(new Date(value));
  }

  constructor() {
    reloadOnChange(
      this.page,
      () => this.connection.revision('records') + this.connection.revision('bots'),
    );
  }

  protected show(item: SharedRecord | null, mode: 'detail' | 'edit' | 'delete') {
    this.selected.set(item);
    this.error.set('');
    this.mode.set(mode);
  }

  protected close(refresh = false) {
    this.mode.set('closed');
    this.selected.set(null);
    this.error.set('');
    if (refresh) {
      if (this.page.hasValue() && this.page.value().rows.length === 1 && this.offset())
        this.offset.update((v) => v - 50);
      this.page.reload();
    }
  }

  protected async decide(item: SharedRecord, remove: boolean) {
    if (this.busy()) return;
    this.busy.set(true);
    const params = { writtenAt: item.writtenAt, kind: this.tab().id };
    try {
      await firstValueFrom(
        remove
          ? this.http.delete('/api/records/' + this.tab().id + '/' + item.id, { params })
          : this.http.post('/api/records/' + item.id + '/confirm', null, { params }),
      );
      this.close(true);
    } catch {
      this.error.set('Nothing changed. Reopen the record and try again.');
      this.page.reload();
    } finally {
      this.busy.set(false);
    }
  }
}
