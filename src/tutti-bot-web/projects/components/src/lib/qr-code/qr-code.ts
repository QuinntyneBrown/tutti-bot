import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

/** Light modules around the code, which scanners need to find it. */
const QUIET_ZONE = 4;

/**
 * A code to scan with a phone (design system "QR code"). The caller encodes the text and passes
 * the square of modules, true where dark. It stays dark on light in both themes.
 * `<tutti-qr-code [modules]="modules" label="QR code to link WhatsApp" />`
 */
@Component({
  selector: 'tutti-qr-code',
  templateUrl: './qr-code.html',
  styleUrl: './qr-code.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    class: 'qr-code',
    role: 'img',
    'data-theme': 'light',
    '[attr.aria-label]': 'label()',
  },
})
export class QrCode {
  readonly modules = input.required<readonly (readonly boolean[])[]>();
  readonly label = input.required<string>();

  protected readonly viewBox = computed(() => {
    const side = this.modules().length + QUIET_ZONE * 2;
    return `0 0 ${side} ${side}`;
  });

  protected readonly path = computed(() =>
    this.modules()
      .flatMap((row, y) =>
        row.map((dark, x) => (dark ? `M${x + QUIET_ZONE} ${y + QUIET_ZONE}h1v1h-1z` : '')),
      )
      .join(''),
  );
}
