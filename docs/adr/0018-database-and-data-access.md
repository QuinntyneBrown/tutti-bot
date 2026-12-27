# ADR 0018: SQLite through Microsoft.Data.Sqlite, with plain SQL migrations

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture sections 1 and 5 require a local database. [ADR 0002](0002-local-database-and-vector-search.md)
proposes SQLite. It does not name the library, the migration method or what was checked.

## Decision

- SQLite, one file `tutti-bot.db`, in write-ahead logging mode, with `foreign_keys=ON`, `secure_delete=ON`
  and `busy_timeout=5000`.
- The host is built on .NET 10. It reads and writes through `Microsoft.Data.Sqlite` with parameterised SQL
  in repository classes. There is no object-relational mapper.
- Migrations are numbered `.sql` files embedded in `TuttiBot.Infrastructure`. `PRAGMA user_version` holds the
  version. Each migration runs in a transaction, after a copy of the database is made with the backup API.

## Checked

Checked on 2026-12-27 against the NuGet feed and a restore on macOS.

| Part | Version | Licence | Native size |
| --- | --- | --- | --- |
| `Microsoft.Data.Sqlite` | 10.0.16 | MIT | managed only |
| `SQLitePCLRaw.bundle_e_sqlite3` and `lib.e_sqlite3` (brought in by the above) | 2.1.14 | Apache-2.0 | 1.6 MB `osx-arm64`, 1.7 MB `osx-x64`, 1.9 MB `win-x64`, 1.8 MB `win-arm64` |
| SQLite itself | 3.54.0, as `sqlite_version()` reports | public domain | inside `lib.e_sqlite3` |

`dotnet list package --vulnerable` named no package. The library was run on `osx-arm64` only. Windows and
Intel Macs have native builds in the package but were not run.

## Reasons

One file needs no server, port or administrator account, and a test makes one in a temporary folder.
The product has few, fixed queries. Plain SQL keeps the bot ID filter of every private query visible to a
review and to a test.

## Alternatives

- Entity Framework Core (MIT): adds a model layer and generated SQL that hide the bot ID filter.
- PostgreSQL with pgvector: needs a server, a port and its own installation and upgrade.

## Consequences

Repositories carry their SQL by hand. The database is not encrypted by Tutti Bot, as ADR 0002 states.
