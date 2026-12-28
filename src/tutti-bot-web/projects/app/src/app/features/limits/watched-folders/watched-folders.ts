import { type HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  inject,
  input,
  model,
  signal,
  viewChild,
} from '@angular/core';
import {
  Button,
  Card,
  FormField,
  FormRow,
  Icon,
  IconButton,
  List,
  ListItem,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { HostConnection } from '../../../core/events/host-connection';
import { FoldersApi } from '../folders-api';

const NOT_CHECKED = 'The folder wasn’t checked. Try again.';

/** The folders in which a new file wakes a bot. The host checks each, and nothing is saved here. */
@Component({
  selector: 'app-watched-folders',
  templateUrl: './watched-folders.html',
  styleUrl: './watched-folders.scss',
  imports: [Button, Card, FormField, FormRow, Icon, IconButton, List, ListItem, TextField],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class WatchedFolders {
  private readonly api = inject(FoldersApi);
  protected readonly connection = inject(HostConnection);

  readonly botName = input.required<string>();
  readonly folders = model.required<readonly string[]>();
  readonly readonly = input(false);

  private readonly field = viewChild.required(TextField);
  protected readonly added = signal('');
  protected readonly checking = signal(false);
  protected readonly problem = signal('');

  protected async add(): Promise<void> {
    if (this.checking()) return;
    this.problem.set('');
    this.checking.set(true);
    try {
      const { path } = await firstValueFrom(this.api.check(this.added()));
      if (this.folders().includes(path)) {
        this.problem.set('This folder is already in the list.');
      } else {
        this.added.set('');
        this.folders.update((folders) => [...folders, path].sort());
      }
    } catch (error) {
      const refusal = (error as HttpErrorResponse).error?.errors?.path?.[0];
      this.problem.set(refusal ?? NOT_CHECKED);
    } finally {
      this.checking.set(false);
    }
  }

  protected remove(folder: string): void {
    this.folders.update((folders) => folders.filter((other) => other !== folder));
    // The button that had the focus is gone.
    this.field().focus();
  }
}
