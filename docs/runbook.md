# Nightly runbook

1. The feed drops files into the inbound share shortly after midnight.
2. The scheduler starts the import jobs in order. Each chains to the next on success.
3. Failures chain to the notification job. Check the error queue table if nothing arrives.
4. Month end requires the reconciliation tools to be run by hand, in order, after the imports.

Most settings live in each tool's `app.config`. Some of the newer tools read `appsettings.json`
instead, and a few read everything through the shared settings helper, which makes it hard to tell
from the outside which keys a tool actually uses.
