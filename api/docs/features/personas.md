# Personas

**Goal:** a persona is either offline (`UserId` null) or linked to a user, so groups can reach real users.

## Rules

- A user may have several personas in one group. Per-user views (balances, settle-up) aggregate by `UserId`, not
  `PersonaId`.
- Only the persona's creator may assign it to a user; anyone else who can see it gets 403.
- Assigning a missing persona, or one the caller cannot see, is 404.
- A persona can be assigned only once: assigning it again to the same user is a no-op (204, nothing changes);
  assigning it to a different user is 409.
- Persona id and user id are required (400).
- Concurrent changes are detected with optimistic concurrency (Postgres `xmin`). The assign handler retries up to
  three times; when retries run out, the endpoint returns 409.

## Endpoints

| Method | Route                          | Success | Failures                                                                              |
|--------|--------------------------------|---------|---------------------------------------------------------------------------------------|
| POST   | /api/personas                  | 201     | 400                                                                                   |
| PUT    | /api/personas/{id}/assignment  | 204     | 400 empty id, 403 not the creator, 404 missing or not visible, 409 assigned to another user or concurrent change |

## Open questions

- Other people claiming a persona goes through invitations (#134), a separate mechanism from assign.
