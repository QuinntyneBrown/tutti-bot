# 0005 The product name in Tutti's brand lockup

Status: Proposed by an agent
Date: 2026-12-27

## Context

The owner requires the Tutti Bot UI to have the same design system as Tutti. Tutti's lockup is the
mark beside a wordmark drawn as SVG strokes, and its design system says never to retype the wordmark
in text. The drawn wordmark says "tutti", so it cannot name Tutti Bot as it is.

The architecture cites ADR 0001, 0003 and 0004, which are not written yet. This record takes 0005 so
that it claims none of them.

## Decision

Keep the lockup and change only the name it spells: "tutti bot".

- The mark, the letters of "tutti", the colours, the heights and the halo are Tutti's, unchanged.
- "bot" uses the same 10-unit round strokes and baseline. Its "t" repeats Tutti's "t". Its "b" and
  "o" are a stem and circles of radius 19.
- The accessible name is "Tutti Bot".
- The mark has no wordmark, so only its accessible name changes.

## Reasons

- Typing "Bot" beside the drawn wordmark would add a type style and break the rule against retyping.
- Showing "tutti" alone would not tell the owner which of the two products is on screen.

## Consequences

- The "b" and "o" are new glyphs. The owner should check them; replacing them changes one SVG in the
  library and one in the Issues Viewer.
- At 24 px high the lockup is about 145 px wide instead of 92 px.
- [SOURCE.md](../design-system/SOURCE.md) records the changed files. The copied design-system pages
  still show Tutti's lockup, because they are Tutti's documentation, unchanged.
