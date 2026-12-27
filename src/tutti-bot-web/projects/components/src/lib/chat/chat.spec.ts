// Traces to: design system "Chat" (L2-010, L2-013)
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ChatMessage } from '../chat-message/chat-message';
import { Chat } from './chat';

@Component({ imports: [Chat, ChatMessage], templateUrl: './chat.spec.host.html' })
class Host {}

describe('Chat', () => {
  it('is a named, polite list that holds its messages in order', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();
    const list = (fixture.nativeElement as HTMLElement).querySelector('ol')!;
    expect(list.classList).toContain('chat');
    expect(list.getAttribute('aria-live')).toBe('polite');
    expect(list.getAttribute('aria-label')).toBe('Messages with Pippa');
    const authors = [...list.querySelectorAll(':scope > li .text-strong')];
    expect(authors.map((a) => a.textContent?.trim())).toEqual(['You', 'Pippa']);
  });
});
