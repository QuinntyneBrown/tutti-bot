/** A synthetic email a bot proposes: long lines, line breaks and markup that must be shown as they are. */
export const anEmail = {
  to: `${'quotes.and.renewals.'.repeat(4)}desk@harbour-brokers.example`,
  subject: 'Renewal of policy HB-204-118 for the blue estate, with the same cover and the same excess as last year',
  body: `Hello,\n\nPlease renew policy HB-204-118 at £412.60 a year.\n<b>${'Unbroken'.repeat(30)}</b>\n\nThank you,\nA synthetic owner`,
};
