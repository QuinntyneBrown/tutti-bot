/** "2027-01-09" as the screens say a day: "9 January 2027". */
export function dayText(day: string): string {
  return new Date(`${day}T00:00:00`).toLocaleDateString('en-GB', {
    day: 'numeric',
    month: 'long',
    year: 'numeric',
  });
}
