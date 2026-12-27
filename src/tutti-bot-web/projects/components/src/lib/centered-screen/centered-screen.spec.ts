// Traces to: design system "Centred screen" (L2-027, L2-065)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { CenteredScreen } from './centered-screen';

@Component({ imports: [CenteredScreen], templateUrl: './centered-screen.spec.host.html' })
class Host {
  readonly narrow = signal(false);
}

describe('CenteredScreen', () => {
  it('holds its content in one column, narrow on request', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const main = (fixture.nativeElement as HTMLElement).querySelector('main')!;
    expect(main.classList).toContain('screen');
    const body = main.querySelector('.screen__body')!;
    expect(body.querySelector('h1')).not.toBeNull();
    expect(body.classList).not.toContain('screen__body--narrow');
    fixture.componentInstance.narrow.set(true);
    await fixture.whenStable();
    expect(body.classList).toContain('screen__body--narrow');
  });
});
