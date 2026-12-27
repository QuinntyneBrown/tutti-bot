import { type NavigationGroup } from './navigation-group';

export const NAVIGATION: readonly NavigationGroup[] = [
  {
    label: 'Bots',
    links: [
      { label: 'Bots', href: '/bots', matches: /^\/bots(\/[^/]+\/(profile|goals|limits))?$/ },
      { label: 'Chat', href: '/chat', matches: /^(\/chat|\/bots\/[^/]+\/chat)$/ },
      { label: 'Meetings', href: '/meetings', matches: /^\/meetings/ },
    ],
  },
  {
    label: 'Work',
    links: [
      { label: 'Approvals', href: '/approvals', matches: /^\/approvals/ },
      { label: 'Jobs', href: '/jobs', matches: /^\/jobs/ },
      { label: 'Action log', href: '/log', matches: /^\/log/ },
    ],
  },
  {
    label: 'Knowledge',
    links: [
      { label: 'Memories', href: '/memories', matches: /\/memories$/ },
      { label: 'Watchlist', href: '/watchlist', matches: /\/watchlist$/ },
      { label: 'Shared records', href: '/records', matches: /^\/records/ },
    ],
  },
  {
    label: 'This computer',
    links: [
      { label: 'Channels', href: '/channels', matches: /^\/channels/ },
      { label: 'Policy', href: '/policy', matches: /^\/policy/ },
      { label: 'Settings', href: '/settings', matches: /^\/settings/ },
      { label: 'Health', href: '/health', matches: /^\/health/ },
    ],
  },
];
