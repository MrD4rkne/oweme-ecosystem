# Personas

**Goal:** a persona is either offline (`UserId` null) or linked to a user, so groups can reach real users.

## Rules

- A user may have several personas in one group. Per-user views (balances, settle-up) aggregate by `UserId`, not
  `PersonaId`.
- Only the persona's creator may claim it.
