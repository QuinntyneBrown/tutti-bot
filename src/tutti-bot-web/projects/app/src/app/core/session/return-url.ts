const STORAGE_KEY = 'tutti-bot.return-url';

export function safeReturnUrl(url: string | null | undefined): string | null {
  if (!url || !url.startsWith('/') || url.startsWith('//')) return null;
  if (url === '/' || url.startsWith('/sign-in')) return null;
  return url;
}

export function rememberReturnUrl(url: string | null | undefined): void {
  const safe = safeReturnUrl(url);
  if (safe) sessionStorage.setItem(STORAGE_KEY, safe);
}

export function takeReturnUrl(): string | null {
  const value = safeReturnUrl(sessionStorage.getItem(STORAGE_KEY));
  sessionStorage.removeItem(STORAGE_KEY);
  return value;
}
