# OweMe

[![Build Nightly](https://github.com/MrD4rkne/oweme-ecosystem/actions/workflows/build-nightly.yml/badge.svg)](https://github.com/MrD4rkne/oweme-ecosystem/actions/workflows/build-nightly.yml)

Manage your debts and credits with ease. OweMe is a simple and intuitive application that helps you keep track of who owes you money and who you owe money to.

## How to run it

Both options need Docker.

### Aspire (dev loop: dashboard, logs, traces)

```bash
dotnet run --project api/aspire/OweMe.AppHost
```

### Docker compose (builds the API from source)

```bash
docker compose up --build
# with logs and traces in Seq (http://localhost:8081):
docker compose -f compose.yaml -f compose.observability.yaml up --build
```

API: http://localhost:5000, Keycloak: http://localhost:8080 (realm `oweme-dev`, user `apiuser` / `Password123!`).

## API

API part of the system, you can find more information in the [API readme](./api/README.md).

## Identity

Keycloak, configured in `compose.yaml`. The dev realm is imported from `auth/realms/dev.json`.

## Dependency updates

Dependabot is the default; Renovate only covers what Dependabot cannot update. Both wait 3 days after a release.

- **Dependabot** (`.github/dependabot.yml`), weekly:
  - NuGet in `api/` (including `Directory.Packages.props`) and the `msbuild-sdks` in the root `global.json`, grouped `nuget-efcore`, `nuget-aspire`, `nuget-microsoft`, `nuget-other`. Majors of runtime-aligned packages are ignored: we stay on .NET 10 LTS.
  - GitHub Actions (SHA-pinned, minor/patch grouped).
  - `ansible-core` (`infra/step_02_configure_vm/requirements.txt`).
- **Renovate** (`renovate.json`, Mend GitHub App), scoped by `includePaths`. Pending updates, including ones still in the 3-day wait, are listed in its Dependency Dashboard issue:
  - Ansible Galaxy collections (`infra/step_02_configure_vm/requirements.yml`): Dependabot has no Galaxy support. `community.general` is held below 14, which moved the Keycloak modules out.
  - `api/dotnet-tools.json`: Dependabot only reads `.config/dotnet-tools.json`.

`.github/workflows/dependabot-auto-merge.yml` auto-merges the `nuget-microsoft` and `nuget-other` groups once required checks pass; everything else is merged by hand. (It has failed at startup since 2026-12-04; until fixed, merge those by hand too.)
Smoke tests are not part of PR CI; the nightly workflow runs them against `docker compose`, so Keycloak/JWT regressions from an auto-merge show up the next day.

## License

See [License file](./LICENSE)
