// Traces to: design system "Selectable row" (L2-041, L2-065)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { SelectableRow } from './selectable-row';

@Component({ imports: [SelectableRow], templateUrl: './selectable-row.spec.host.html' })
class Host {
  readonly selected = signal(false);
  readonly stack = signal(false);
  clicks = 0;
}

describe('SelectableRow', () => {
  it('is a native button that says which row is current', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const row = (fixture.nativeElement as HTMLElement).querySelector('button')!;
    expect(row.type).toBe('button');
    expect(row.classList).toContain('list__item--selectable');
    expect(row.querySelector('.list__title')?.textContent).toBe('Email the insurance broker');
    expect(row.querySelector('.list__meta')?.textContent).toBe('Pippa · Expires tomorrow');
    expect(row.querySelector('#trail')).not.toBeNull();
    expect(row.hasAttribute('aria-current')).toBe(false);
    row.click();
    expect(fixture.componentInstance.clicks).toBe(1);
    fixture.componentInstance.selected.set(true);
    fixture.componentInstance.stack.set(true);
    await fixture.whenStable();
    expect(row.getAttribute('aria-current')).toBe('true');
    expect(row.classList).toContain('list__item--stack');
  });
});
