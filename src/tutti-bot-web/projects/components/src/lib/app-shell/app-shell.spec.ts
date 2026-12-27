// Traces to: design system "App shell" (L2-044, L2-065)
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { AppShell } from './app-shell';

@Component({ imports: [AppShell], templateUrl: './app-shell.spec.host.html' })
class Host {}

describe('AppShell', () => {
  it('puts the navigation beside one focusable main landmark', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const shell = (fixture.nativeElement as HTMLElement).querySelector('tutti-app-shell')!;
    expect(shell.classList).toContain('sidebar-layout');
    expect(shell.firstElementChild?.id).toBe('nav');
    const main = shell.querySelector('main')!;
    expect(main.id).toBe('main');
    expect(main.getAttribute('tabindex')).toBe('-1');
    expect(main.firstElementChild?.id).toBe('header');
    expect(main.querySelector('.app-shell__content #page')).not.toBeNull();
  });
});
