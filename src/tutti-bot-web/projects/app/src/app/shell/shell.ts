import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import {
  AppFrame,
  AppShell,
  Banner,
  Drawer,
  Icon,
  IconButton,
  SidebarNavigation,
  ThemeToggle,
  ToastRegion,
  TopBar,
  type SidebarGroup,
  type SidebarNavigateEvent,
} from '@tutti/components';
import { filter, map } from 'rxjs';
import { HostConnection } from '../core/events/host-connection';
import { ApprovalBadge } from './approval-badge/approval-badge';
import { NAVIGATION } from './navigation';
import { NewReplies } from './new-replies';
import { SystemBanners } from './system-banners/system-banners';
import { WaitingApprovals } from './waiting-approvals';

/** The frame around every signed-in screen: top bar, sidebar or drawer, and banners. */
@Component({
  selector: 'app-shell',
  templateUrl: './shell.html',
  styleUrl: './shell.scss',
  imports: [
    AppFrame,
    AppShell,
    ApprovalBadge,
    Banner,
    DatePipe,
    Drawer,
    Icon,
    IconButton,
    RouterOutlet,
    SidebarNavigation,
    SystemBanners,
    ThemeToggle,
    ToastRegion,
    TopBar,
  ],
  providers: [NewReplies, WaitingApprovals],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Shell {
  private readonly router = inject(Router);
  protected readonly connection = inject(HostConnection);

  /** Announces new replies for as long as the shell is there. */
  protected readonly replies = inject(NewReplies);
  protected readonly waiting = inject(WaitingApprovals).waiting;

  protected readonly menuOpen = signal(false);
  private readonly url = toSignal(
    this.router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      map((event) => event.urlAfterRedirects),
    ),
    { initialValue: this.router.url },
  );
  protected readonly groups = computed<SidebarGroup[]>(() => {
    const waiting = this.waiting();
    const path = this.url().split(/[?#]/)[0];
    return NAVIGATION.map((group) => ({
      label: group.label,
      links: group.links.map(({ label, icon, href, matches }) => ({
        label,
        icon,
        href,
        current: matches.test(path),
        ...(href === '/approvals' && waiting > 0
          ? { count: waiting, countLabel: `${waiting} waiting` }
          : {}),
      })),
    }));
  });

  constructor() {
    this.connection.start();
  }

  protected open({ link, event }: SidebarNavigateEvent): void {
    this.follow(event, link.href);
  }

  /** The top bar's home link is a plain anchor. */
  protected home(event: MouseEvent): void {
    if ((event.target as Element).closest('.topbar__brand')) this.follow(event, '/bots');
  }

  private follow(event: MouseEvent, href: string): void {
    // A modified click opens a tab or window, as the browser does with any link.
    if (event.ctrlKey || event.metaKey || event.shiftKey || event.button !== 0) return;
    event.preventDefault();
    this.menuOpen.set(false);
    void this.router.navigateByUrl(href);
  }
}
