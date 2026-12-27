# ADR 0012: UI sign-in and Tutti's design system

**Status:** Proposed by an agent. The owner has not accepted it.
**Date:** 2026-12-27

## Context

Architecture section 8 asks for a session and CSRF protection without saying how the owner signs in. The design system is Tutti's. [docs/design-system](../design-system/SOURCE.md) and the `@tutti/components` library are copied from Tutti commit `c85fea32`, with a check that fails when a copied file drifts without a recorded reason. [ADR 0005](0005-product-name-in-the-brand-lockup.md) covers the product name in the lockup.

## Decision

- A command of the installed host prints and opens a single-use link, valid for 60 s. It sets an `HttpOnly`, `SameSite=Strict` session cookie that ends after 12 hours without use. Changing requests carry a CSRF token. The host rejects any other `Host` or `Origin`.
- The Angular app is built from that library and the design system's pages. It adds no token. Components the screens need and Tutti lacks are added to the copy, built from Tutti's tokens, in their own stylesheet, and [listed](../design-system/SOURCE.md#additions). A new token or a change to a Tutti component is raised to the owner.

## Reasons

Loopback alone does not stop another local user or a web page in the owner's browser. A recorded copy builds and tests without access to the Tutti checkout.

## Consequences

Updating the design system is a deliberate copy with a new recorded commit.
