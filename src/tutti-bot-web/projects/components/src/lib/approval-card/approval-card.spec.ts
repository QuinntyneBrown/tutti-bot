// Traces to: design system "Approval card" (L2-035, L2-036, L2-038)
import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { InlineMessage } from '../inline-message/inline-message';
import { ApprovalActions } from './approval-actions';
import { ApprovalAnswer } from './approval-answer';
import { ApprovalCard } from './approval-card';

@Component({
  imports: [ApprovalCard, InlineMessage],
  templateUrl: './approval-card.spec.host.html',
})
class Host {
  readonly actions = signal<ApprovalActions>('decide');
  readonly answering = signal<ApprovalAnswer | null>(null);
  readonly disabled = signal(false);
  readonly events: string[] = [];
}

async function render() {
  const fixture = TestBed.createComponent(Host);
  await fixture.whenStable();
  const card = (fixture.nativeElement as HTMLElement).querySelector('section')!;
  const buttons = () => [...card.querySelectorAll('button')];
  return { fixture, host: fixture.componentInstance, card, buttons };
}

describe('ApprovalCard', () => {
  it('is a region named by its heading, with the message above the content', async () => {
    const { card } = await render();
    const title = card.querySelector('h2')!;
    expect(card.getAttribute('aria-labelledby')).toBe(title.id);
    expect(title.textContent).toBe('Email the insurance broker');
    expect(card.querySelector('.kind-tag')?.textContent?.trim()).toBe('email.send');
    const body = card.querySelector('.approval-card__body')!;
    expect(body.firstElementChild?.tagName).toBe('TUTTI-INLINE-MESSAGE');
    expect(body.lastElementChild?.id).toBe('content');
  });

  it('emits the owner’s answer', async () => {
    const { host, buttons } = await render();
    buttons()[0].click();
    buttons()[1].click();
    expect(host.events).toEqual(['decline', 'approve']);
  });

  it('disables both buttons and marks the chosen one busy while saving', async () => {
    const { fixture, host, card, buttons } = await render();
    host.answering.set('approve');
    await fixture.whenStable();
    const [decline, approve] = buttons();
    expect(card.getAttribute('aria-busy')).toBe('true');
    expect(decline.disabled).toBe(true);
    expect(decline.hasAttribute('aria-busy')).toBe(false);
    expect(approve.getAttribute('aria-busy')).toBe('true');
    expect(approve.textContent?.trim()).toBe('Approving…');
  });

  it('takes no answer while disabled', async () => {
    const { fixture, host, card, buttons } = await render();
    host.disabled.set(true);
    await fixture.whenStable();
    expect(buttons().every((button) => button.disabled)).toBe(true);
    expect(card.getAttribute('aria-busy')).toBeNull();
  });

  it('offers only retry, or nothing', async () => {
    const { fixture, host, card, buttons } = await render();
    host.actions.set('retry');
    await fixture.whenStable();
    expect(buttons().map((b) => b.textContent?.trim())).toEqual(['Try again…']);
    buttons()[0].click();
    expect(host.events).toEqual(['retry']);
    host.actions.set('none');
    await fixture.whenStable();
    expect(card.querySelector('.approval-card__footer')).toBeNull();
  });
});
