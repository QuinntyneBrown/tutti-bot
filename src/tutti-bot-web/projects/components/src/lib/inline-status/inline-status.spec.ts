// Traces to: the design system's Inline message page (.inline-status)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { InlineStatus, type InlineStatusTone } from './inline-status';

@Component({
  imports: [InlineStatus],
  templateUrl: './inline-status.spec.host.html',
})
class Host {
  readonly tone = signal<InlineStatusTone>('neutral');
}

describe('InlineStatus', () => {
  it('says the state in words and takes the class of its tone', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const status = fixture.nativeElement.querySelector('tutti-inline-status') as HTMLElement;
    expect(status.textContent).toBe('Paused');
    expect(status.className).toBe('inline-status inline-status--neutral');

    fixture.componentInstance.tone.set('warning');
    await fixture.whenStable();
    expect(status.className).toBe('inline-status inline-status--warning');
  });
});
