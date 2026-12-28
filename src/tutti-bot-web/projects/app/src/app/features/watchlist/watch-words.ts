import { type Price } from './price';

/** "£649.00", or "649.00 XYZ" for a code that no currency has. */
export function money({ amount, currency }: Price): string {
  return new Intl.NumberFormat('en-GB', { style: 'currency', currency }).format(amount);
}

/** The site of a page's address. */
export function site(address: string): string {
  return URL.parse(address)?.host ?? address;
}

/** A page's address without what every address starts with. */
export function page(address: string): string {
  return address.replace(/^https?:\/\//, '');
}

export function capital(text: string): string {
  return text.charAt(0).toUpperCase() + text.slice(1);
}
