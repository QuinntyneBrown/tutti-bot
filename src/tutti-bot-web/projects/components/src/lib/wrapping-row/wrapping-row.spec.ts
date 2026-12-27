// Traces to: design system "Wrapping row" (L2-041, L2-044)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { WrappingRow } from './wrapping-row';

@Component({ imports: [WrappingRow], templateUrl: './wrapping-row.spec.host.html' })
class Host {
  readonly stack = signal(false);
}

describe('WrappingRow', () => {
  it('is a list row with lead, text and controls in that order', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const row = (fixture.nativeElement as HTMLElement).querySelector('li')!;
    expect(row.classList).toContain('list__item--wrap');
    expect([...row.children].map((c) => c.id || c.className)).toEqual([
      'lead',
      'list__body',
      'control',
    ]);
    expect(row.querySelector('.list__meta')?.textContent).toBe('Read only');
    fixture.componentInstance.stack.set(true);
    await fixture.whenStable();
    expect(row.classList).toContain('list__item--stack');
  });
});
