# Synthetic corpus

Every file in this repository is **generated test data**. There is no real company, no real
customer, no real credential and no real loan here. The names, connection strings and passwords
are invented and exist so that static-analysis tooling has something lifelike to find.

Regenerate it with `scripts/generate-fileauto-estate-xl.py` (deterministic for a given seed).

## What is planted here

- One credential (`svc_fileauto`) written **three different ways** across this repository and the
  portal -- the cross-estate duplicate-credential finding.
- A secret written as a reference (`keyvault:servicing/report-pw`) and another that is merely a file
  path (`C:\keys\archive.txt`). One is a recognised scheme, the other is not a scheme at all.
- Config keys declared and never read -- dead configuration.
- Tools that read configuration only through the shared helper, so their keys cannot be named from
  source. Those components must report a **withheld** verdict, not "unused".
- A God class owning twelve pipeline steps.
- Four near-identical tools cloned from one another.
- A scheduler task pointing at an executable no project in the estate builds.
- A scheduler job with no trigger that is reached by a chain -- scheduled, not orphaned.
- A disabled job that nobody removed.
- One tool whose assembly name differs from its project name, so the scheduler cannot resolve it by
  file stem.
- Failure chains (`Condition="Error"`) alongside the success path.
