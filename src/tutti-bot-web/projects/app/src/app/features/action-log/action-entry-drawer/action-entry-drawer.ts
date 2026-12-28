import { type HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input, output } from '@angular/core';
import {
  Button,
  DescriptionList,
  Drawer,
  DrawerEyebrow,
  Fact,
  InlineMessage,
  InlineStatus,
  KindTag,
  Skeleton,
} from '@tutti/components';
import { ActionLogApi } from '../action-log-api';
import { titleOf, toneOf } from '../action-words';
import { entryFacts } from '../entry-facts';

/** One entry of the action log in full. Nothing in it can be changed. */
@Component({
  selector: 'app-action-entry-drawer',
  templateUrl: './action-entry-drawer.html',
  styleUrl: './action-entry-drawer.scss',
  imports: [
    Button,
    DescriptionList,
    Drawer,
    DrawerEyebrow,
    Fact,
    InlineMessage,
    InlineStatus,
    KindTag,
    Skeleton,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ActionEntryDrawer {
  /** The entry to show; without one the drawer is closed. */
  readonly id = input<string>();
  readonly closed = output<void>();

  protected readonly toneOf = toneOf;
  protected readonly resource = inject(ActionLogApi).one(() => this.id());
  protected readonly entry = computed(() =>
    this.resource.hasValue() ? this.resource.value() : undefined,
  );
  protected readonly facts = computed(() => {
    const entry = this.entry();
    return entry ? entryFacts(entry) : [];
  });
  protected readonly missing = computed(
    () => (this.resource.error() as HttpErrorResponse | undefined)?.status === 404,
  );
  protected readonly heading = computed(() => {
    const entry = this.entry();
    if (entry) return titleOf(entry.row);
    return this.missing() ? 'There’s no entry here' : 'Action';
  });
}
