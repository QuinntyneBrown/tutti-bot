import { type NavigationGroup } from './navigation-group';

export const NAVIGATION: readonly NavigationGroup[] = [
  {
    label: 'Bots',
    links: [
      {
        label: 'Bots',
        icon: 'bot',
        href: '/bots',
        matches: /^\/bots(\/[^/]+\/(profile|goals|limits))?$/,
      },
      {
        label: 'Chat',
        icon: 'message-square',
        href: '/chat',
        matches: /^(\/chat|\/bots\/[^/]+\/chat)$/,
      },
      { label: 'Meetings', icon: 'users-round', href: '/meetings', matches: /^\/meetings/ },
    ],
  },
  {
    label: 'Work',
    links: [
      { label: 'Approvals', icon: 'circle-check-big', href: '/approvals', matches: /^\/approvals/ },
      { label: 'Jobs', icon: 'list-checks', href: '/jobs', matches: /^\/jobs/ },
      { label: 'Action log', icon: 'scroll-text', href: '/log', matches: /^\/log/ },
    ],
  },
  {
    label: 'Knowledge',
    links: [
      { label: 'Memories', icon: 'brain-circuit', href: '/memories', matches: /\/memories$/ },
      { label: 'Watchlist', icon: 'eye', href: '/watchlist', matches: /\/watchlist$/ },
      { label: 'Shared records', icon: 'book-open', href: '/records', matches: /^\/records/ },
    ],
  },
  {
    label: 'This computer',
    links: [
      { label: 'Channels', icon: 'radio-tower', href: '/channels', matches: /^\/channels/ },
      { label: 'Policy', icon: 'shield-check', href: '/policy', matches: /^\/policy/ },
      { label: 'Settings', icon: 'settings', href: '/settings', matches: /^\/settings/ },
      { label: 'Health', icon: 'heart-pulse', href: '/health', matches: /^\/health/ },
    ],
  },
];
