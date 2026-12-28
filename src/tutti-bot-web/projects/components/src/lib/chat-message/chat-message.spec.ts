// Traces to: design system "Chat" (L2-010, L2-013, L2-045, L2-052)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ChatMessage } from './chat-message';

@Component({ imports: [ChatMessage], templateUrl: './chat-message.spec.host.html' })
class Host {
  readonly own = signal(false);
  readonly list = signal(false);
  readonly channel = signal<string | undefined>(undefined);
  readonly status = signal<string | undefined>(undefined);
  readonly pending = signal<string | undefined>(undefined);
}

async function render() {
  const fixture = TestBed.createComponent(Host);
  await fixture.whenStable();
  const item = (fixture.nativeElement as HTMLElement).querySelector('li')!;
  return { fixture, host: fixture.componentInstance, item };
}

describe('ChatMessage', () => {
  it('shows author, time and text, with the flag in the meta and the status after it', async () => {
    const { item } = await render();
    const meta = item.querySelector('.chat__meta')!;
    expect(meta.textContent).toContain('Pippa');
    expect(meta.querySelector('.chat__time')?.textContent).toBe('13:55');
    expect(meta.querySelector('#flag')).not.toBeNull();
    expect(item.querySelector('.chat__text')?.textContent?.trim()).toBe('The page lists £398.00.');
    expect(item.lastElementChild?.id).toBe('status');
  });

  it('moves the owner’s messages right and names the channel', async () => {
    const { fixture, host, item } = await render();
    expect(item.classList).not.toContain('chat__item--own');
    host.own.set(true);
    host.channel.set('WhatsApp');
    await fixture.whenStable();
    expect(item.classList).toContain('chat__item--own');
    expect(item.querySelector('.chat__meta')?.textContent).toContain('WhatsApp');
  });

  it('says quietly below the message what happens to it', async () => {
    const { fixture, host, item } = await render();
    host.status.set('Saving…');
    await fixture.whenStable();
    expect(item.querySelector('.chat__status')?.textContent).toBe('Saving…');
    expect(item.querySelector('.chat__status')?.getAttribute('role')).toBe('status');
  });

  it('shows a list in place of the text', async () => {
    const { fixture, host, item } = await render();
    expect(item.querySelector('#list')).toBeNull();
    host.list.set(true);
    await fixture.whenStable();
    expect(item.querySelector('#list')).not.toBeNull();
    expect(item.querySelector('.chat__bubble')).toBeNull();
    expect(item.querySelector('.chat__meta')?.textContent).toContain('Pippa');
  });

  it('shows only a spinner and a status while pending', async () => {
    const { fixture, host, item } = await render();
    host.pending.set('Pippa is thinking');
    await fixture.whenStable();
    expect(item.querySelector('[role="status"]')?.textContent).toBe('Pippa is thinking');
    expect(item.querySelector('tutti-spinner')?.getAttribute('aria-hidden')).toBe('true');
    expect(item.querySelector('.chat__meta')).toBeNull();
  });
});
