// Traces to: the design system's .disclosure
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Disclosure } from './disclosure';

@Component({ imports: [Disclosure], templateUrl: './disclosure.spec.host.html' })
class Host {}

describe('Disclosure', () => {
  it('is a native details element whose summary opens its content', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const details = fixture.nativeElement.querySelector('details') as HTMLDetailsElement;

    expect(details.open).toBe(false);
    expect(details.querySelector('summary')?.textContent).toBe('How to');
    expect(details.querySelector('.disclosure__body')?.textContent).toBe('Steps');
    details.querySelector('summary')?.click();
    expect(details.open).toBe(true);
  });
});
