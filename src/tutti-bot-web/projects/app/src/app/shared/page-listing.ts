/** One page of a longer list, as the host gives it. */
export interface PageListing {
  readonly items: readonly unknown[];
  /** From 1. */
  readonly page: number;
  readonly total: number;
}

const PAGE_SIZE = 50;

export const pageCount = ({ total }: PageListing): number => Math.ceil(total / PAGE_SIZE);

/** "51–100 of 1,284" */
export function pageRange({ items, page, total }: PageListing): string {
  const before = (page - 1) * PAGE_SIZE;
  const [first, last, all] = [before + 1, before + items.length, total].map((count) =>
    count.toLocaleString('en-GB'),
  );
  return `${first}–${last} of ${all}`;
}
