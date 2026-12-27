// Traces to: design system "QR code" (L2-046)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { QrCode } from './qr-code';

@Component({ imports: [QrCode], templateUrl: './qr-code.spec.host.html' })
class Host {
  readonly modules = signal([
    [true, false],
    [false, true],
  ]);
}

describe('QrCode', () => {
  it('is a named image, always light, with a quiet zone around the dark modules', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const code = (fixture.nativeElement as HTMLElement).querySelector('tutti-qr-code')!;
    expect(code.getAttribute('role')).toBe('img');
    expect(code.getAttribute('aria-label')).toBe('QR code to link WhatsApp');
    expect(code.getAttribute('data-theme')).toBe('light');
    expect(code.querySelector('svg')?.getAttribute('viewBox')).toBe('0 0 10 10');
    expect(code.querySelector('path')?.getAttribute('d')).toBe('M4 4h1v1h-1zM5 5h1v1h-1z');
    fixture.componentInstance.modules.set([[false]]);
    await fixture.whenStable();
    expect(code.querySelector('path')?.getAttribute('d')).toBe('');
  });
});
