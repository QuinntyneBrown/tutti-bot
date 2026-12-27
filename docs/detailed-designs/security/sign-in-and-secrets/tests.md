# Test scenarios: Sign in to the local UI and keep secrets

Design: [README.md](README.md). Levels and shared fixtures are in [testing.md](../../testing.md).

## L2-049: Loopback only, with session and CSRF protection

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-049-1 | 1 | I | Connect to every port of the product from the computer's network address | Refused |
| TS-049-2 | 2 | I | Call each UI route with no cookie | 401 |
| TS-049-3 | 3 | I | Send a change with no token, a wrong token, a foreign `Host` and a foreign `Origin` | Refused; nothing changes |
| TS-049-4 | 4 | I | Redeem a link twice and one 61 s old | No session |
| TS-049-5 | 5 | I | Advance 12 hours since last use | Refused |
| TS-049-6 | 6 | E | Read every response header and run the UI with CSP violations collected | The policy allows no inline or third-party script; no violation |
| TS-049-7 | 7 | E | Run the shared viewport check of [testing.md](../../testing.md#viewport-check) on Sign In states | No sideways scroll at 360, 576, 768, 992 and 1200 px; the message and instruction are visible, unclipped and operable |

## L2-050: Secrets in the credential store

| Scenario | AC | Level | Arrange and act | Expected |
| --- | --- | --- | --- | --- |
| TS-050-1 | 1 | I | Configure with synthetic secrets; search files, database, logs, process command lines and API responses | None is found |
| TS-050-2 | 2 | I | Copy the WhatsApp state folder and read it without the key | No key material is readable and it cannot connect |
| TS-050-3 | 3 | I | Make the store unavailable and use email and Tutti | Each stops with a clear reason; nothing is written in plain text |
