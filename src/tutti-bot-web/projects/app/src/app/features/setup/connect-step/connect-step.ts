import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  Injector,
  afterNextRender,
  computed,
  inject,
  input,
  linkedSignal,
  output,
  signal,
  viewChild,
} from '@angular/core';
import {
  FormField as BoundField,
  form,
  readonly,
  submit,
  type ValidationError,
} from '@angular/forms/signals';
import {
  Button,
  Form,
  FormActions,
  FormField,
  Icon,
  InlineMessage,
  TextField,
} from '@tutti/components';
import { firstValueFrom } from 'rxjs';
import { type FieldErrors } from '../../../shared/field-errors';
import { type EngineConnection } from '../engine-connection';
import { type EngineSettings } from '../engine-settings';
import { SetupApi } from '../setup-api';

const USUAL_ADDRESS = 'https://localhost:7443';
const UNANSWERED = { title: 'The host didn’t answer.', detail: 'Nothing was changed. Try again.' };

/** Asks for Tutti's address and client token and shows the name that Tutti knows the client by. */
@Component({
  selector: 'app-connect-step',
  templateUrl: './connect-step.html',
  styleUrl: './connect-step.scss',
  imports: [BoundField, Button, Form, FormActions, FormField, Icon, InlineMessage, TextField],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ConnectStep {
  private readonly api = inject(SetupApi);
  private readonly injector = inject(Injector);
  private readonly formLayout = viewChild.required(Form);

  readonly settings = input.required<EngineSettings>();
  readonly finished = output<void>();

  private readonly entered = linkedSignal<EngineConnection>(() => ({
    address: this.settings().address ?? USUAL_ADDRESS,
    token: '',
  }));
  protected readonly connecting = signal(false);
  protected readonly form = form(this.entered, (path) => {
    readonly(path, () => this.connecting());
  });
  protected readonly failure = signal<typeof UNANSWERED | null>(null);

  /** The name from Tutti, until another address or token is entered. */
  protected readonly clientName = linkedSignal<EngineConnection, string | null>({
    source: this.entered,
    computation: () => null,
  });
  protected readonly tokenHelp = computed(() => {
    const kept = this.settings().clientName ? ' Leave it empty to use the stored one.' : '';
    return `Stored in ${this.settings().tokenStore} only.${kept}`;
  });

  protected connect(): void {
    if (this.connecting()) return;
    if (this.clientName()) {
      this.finished.emit();
      return;
    }
    this.failure.set(null);
    void submit(this.form, async () => {
      this.connecting.set(true);
      try {
        const { clientName } = await firstValueFrom(this.api.connect(this.entered()));
        this.clientName.set(clientName);
        return undefined;
      } catch (error) {
        return this.refused(error as HttpErrorResponse);
      } finally {
        this.connecting.set(false);
      }
    });
  }

  /** The answer came after the form moved focus, so it is moved here. */
  private focusRefused(): void {
    afterNextRender(() => this.formLayout().focusFirstInvalid(), { injector: this.injector });
  }

  private refused(error: HttpErrorResponse): ValidationError.WithFieldTree[] | undefined {
    const errors: FieldErrors | undefined = error.status === 400 ? error.error?.errors : undefined;
    if (errors) {
      this.focusRefused();
      return (['address', 'token'] as const).flatMap((field) =>
        (errors[field] ?? []).map((message) => ({
          kind: 'refused',
          message,
          fieldTree: this.form[field],
        })),
      );
    }
    this.failure.set(error.error?.title && error.error.detail ? error.error : UNANSWERED);
    return undefined;
  }
}
