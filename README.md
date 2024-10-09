# BatchTools

The console applications that move files between the shared folders and the servicing database.
One project per job. The scheduler runs them overnight; a few are run by hand during month end.

## Layout

| Path | Holds |
|---|---|
| `src/` | one project per tool |
| `lib/` | the two shared libraries every tool references |
| `scripts/` | PowerShell and cmd wrappers that run several tools in sequence |
| `scheduler/` | exported scheduler job definitions |

## Building

    dotnet build BatchTools.sln -c Release

Deployment copies the published output to the batch server. See `docs/runbook.md`.
