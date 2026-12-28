import { ChangeDetectionStrategy, Component, input, model, signal, viewChild } from '@angular/core';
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

/** The times of the day at which a bot looks for news. Nothing is saved here. */
@Component({
  selector: 'app-research-times',
  templateUrl: './research-times.html',
  styleUrl: './research-times.scss',
  imports: [Button, Card, FormField, FormRow, Icon, IconButton, List, ListItem, TextField],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResearchTimes {
  readonly botName = input.required<string>();
  /** As "08:00", in order of the day. */
  readonly times = model.required<readonly string[]>();
  readonly readonly = input(false);

  private readonly field = viewChild.required(TextField);
  protected readonly added = signal('');
  protected readonly problem = signal('');

  protected add(): void {
    const time = this.added();
    if (!/^\d\d:\d\d$/.test(time)) {
      this.problem.set('Enter a time.');
    } else if (this.times().includes(time)) {
      this.problem.set(`${time} is already in the list.`);
    } else {
      this.problem.set('');
      this.added.set('');
      this.times.update((times) => [...times, time].sort());
    }
  }

  protected remove(time: string): void {
    this.times.update((times) => times.filter((other) => other !== time));
    // The button that had the focus is gone.
    this.field().focus();
  }
}
