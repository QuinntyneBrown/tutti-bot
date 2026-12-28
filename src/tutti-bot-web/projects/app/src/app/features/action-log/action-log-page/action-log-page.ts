import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  inject,
  input,
  linkedSignal,
  signal,
  viewChild,
} from '@angular/core';
import { Router } from '@angular/router';
import {
  Button,
  Card,
  EmptyState,
  InlineMessage,
  InlineStatus,
  KindTag,
  List,
  ListItem,
  Pagination,
  Skeleton,
} from '@tutti/components';
import { HostConnection } from '../../../core/events/host-connection';
import { type LoadState } from '../../../shared/load-state';
import { pageCount, pageRange } from '../../../shared/page-listing';
import { reloadOnChange } from '../../../shared/reload-on-change';
import { when } from '../../../shared/when';
import { BotsApi } from '../../bots/bots-api';
import { PolicyApi } from '../../policy/policy-api';
import { ActionEntryDrawer } from '../action-entry-drawer/action-entry-drawer';
import { type ActionFilter } from '../action-filter';
import { type ActionListing } from '../action-listing';
import { ActionLogApi } from '../action-log-api';
import { type ActionRow } from '../action-row';
import { policyOf, titleOf, toneOf } from '../action-words';
import { LogFilters } from '../log-filters/log-filters';

const ALL: ActionFilter = { bot: '', kind: '', outcome: '' };

/** Every action that ended or was rejected, the last first, narrowed by bot, kind and outcome. */
@Component({
  selector: 'app-action-log-page',
  templateUrl: './action-log-page.html',
  styleUrl: './action-log-page.scss',
  imports: [
    ActionEntryDrawer,
    Button,
    Card,
    EmptyState,
    InlineMessage,
    InlineStatus,
    KindTag,
    List,
    ListItem,
    LogFilters,
    Pagination,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ActionLogPage {
  protected readonly pageRange = pageRange;
  protected readonly pageCount = pageCount;
  protected readonly titleOf = titleOf;
  protected readonly toneOf = toneOf;

  /** The opened entry, from the address. */
  readonly id = input<string>();

  private readonly router = inject(Router);
  private readonly botList = inject(BotsApi).list();
  protected readonly bots = computed(() => (this.botList.hasValue() ? this.botList.value() : []));
  private readonly rules = inject(PolicyApi).of(() => '');
  protected readonly kinds = computed(() =>
    this.rules.hasValue() ? this.rules.value().map(({ kind }) => kind) : [],
  );

  protected readonly filter = signal(ALL);
  protected readonly page = linkedSignal({ source: this.filter, computation: () => 1 });
  protected readonly entries = inject(ActionLogApi).list(this.filter, this.page);
  /** The page read last, which stays while the next one is read. */
  private readonly read = linkedSignal<ActionListing | undefined, ActionListing | undefined>({
    source: () => (this.entries.hasValue() ? this.entries.value() : undefined),
    computation: (now, before) => now ?? before?.value,
  });
  protected readonly state = computed<LoadState<ActionListing>>(() => {
    const listing = this.read();
    if (this.entries.error()) return { kind: 'failed' };
    if (!listing) return { kind: 'loading' };
    return listing.total === 0 ? { kind: 'empty' } : { kind: 'content', value: listing };
  });
  protected readonly narrowed = computed(() => Object.values(this.filter()).some(Boolean));
  protected readonly nothing = computed(() => {
    const { bot, kind, outcome } = this.filter();
    const name = this.bots().find(({ id }) => id === bot)?.name;
    const action = `No ${kind && kind + ' '}action${name ? ` of ${name}` : ''}`;
    return outcome ? `${action} has finished as ${outcome}.` : `${action} is in the log.`;
  });
  private readonly heading = viewChild.required<ElementRef<HTMLElement>>('heading');

  constructor() {
    const connection = inject(HostConnection);
    reloadOnChange(this.botList, () => connection.revision('bots'));
    reloadOnChange(
      this.entries,
      () => connection.revision('work') + connection.revision('approvals'),
    );
  }

  protected meta(row: ActionRow): string {
    return [row.bot ?? 'Deleted bot', when(new Date(row.endedAt)), policyOf(row)]
      .filter(Boolean)
      .join(' · ');
  }

  protected open(id?: number): void {
    void this.router.navigate(id === undefined ? ['/log'] : ['/log', id]);
  }

  protected turn(page: number): void {
    this.page.set(page);
    // The buttons are below the list, and reading goes on at its top.
    this.heading().nativeElement.scrollIntoView();
  }

  protected clear(): void {
    this.filter.set(ALL);
    // The button goes away with the message.
    this.heading().nativeElement.focus();
  }
}
