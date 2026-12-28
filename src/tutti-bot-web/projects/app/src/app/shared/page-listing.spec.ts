import { pageCount, pageRange } from './page-listing';

describe('pageRange', () => {
  it('counts from the first entry of the page', () => {
    const items = Array.from({ length: 50 });
    expect(pageRange({ items, page: 2, total: 1284 })).toBe('51–100 of 1,284');
    expect(pageRange({ items: [1], page: 26, total: 1251 })).toBe('1,251–1,251 of 1,251');
    expect(pageCount({ items, page: 1, total: 1284 })).toBe(26);
  });
});
