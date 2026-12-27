// Traces to: design system "Split view" (L2-065)
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { SplitView } from './split-view';

@Component({ imports: [SplitView], templateUrl: './split-view.spec.host.html' })
class Host {}

describe('SplitView', () => {
  it('puts the list before the detail', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const split = (fixture.nativeElement as HTMLElement).querySelector('tutti-split-view')!;
    expect(split.classList).toContain('split');
    expect(split.firstElementChild?.id).toBe('list');
    expect(split.querySelector('.split__detail #detail')).not.toBeNull();
  });
});
