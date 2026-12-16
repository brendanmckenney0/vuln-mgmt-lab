# Vulnerability Management Lab — .NET / Azure

A personal lab that runs the full vulnerability management lifecycle on a small,
intentionally vulnerable ASP.NET Core API:

**Scan -> Triage -> Prioritize -> Ticket -> Fix -> Rescan -> Report**

Built to mirror a real program: multiple scanner types (SAST, DAST, SCA, container),
false-positive triage with written reasons, SLA-based remediation tickets, fix
validation by rescan only, and program metrics (MTTD, MTTR, SLA compliance).

> **Lab safety:** This app is vulnerable on purpose. Run it only on localhost or a
> private network you own. Never deploy it publicly, never point the scanners in
> this repo at systems you do not own, and never use employer systems or data.
> See `SECURITY.md`.

## Stack

- ASP.NET Core API (C#) — see `src/VulnLab.Api/`
- SQLite via raw ADO.NET (one seeded SQL injection lives here, on purpose)
- Docker (intentionally older base image, flagged by container scanning)
- Scanners: CodeQL + Semgrep (SAST), OWASP ZAP (DAST), Dependabot (SCA), Trivy (container + SCA)

## Quick start (on your Mac)

```bash
# Prereq: .NET 8 SDK + Docker Desktop
dotnet run --project src/VulnLab.Api
# API on http://localhost:5080  (see launchSettings / console output)

# Or in Docker:
docker build -t vulnlab:local .
docker run --rm -p 5080:8080 vulnlab:local
```

Then follow `docs/START-HERE.md` — it is the weekend runbook, step by step.

## Seeded findings

10 known issues are planted and mapped to expected scanner / CWE results in
`docs/seeded-vulnerabilities.md`. The point is not finding them (you have the map),
the point is running the *process* around them like a real program: triage notes,
tickets, SLAs, fixes, and rescan proof.

## Results (fill in after your first full cycle)

| Metric | Before fixes | After fixes |
|---|---|---|
| Critical findings | TBD | TBD |
| High findings | TBD | TBD |
| Medium findings | TBD | TBD |
| False positives triaged out (with reasons) | TBD | — |
| Mean time to detect (MTTD) | TBD | — |
| Mean time to remediate (MTTR) | — | TBD |
| Closed inside SLA | — | TBD % |

Full log: `docs/remediation-log.md` · Metrics definitions: `docs/metrics.md`

## Repo layout

```
src/VulnLab.Api/        The vulnerable API (each flaw marked VULN-00x in code)
docs/START-HERE.md      Weekend runbook: scan, triage, ticket, fix, rescan
docs/seeded-vulnerabilities.md   Answer key: flaw -> CWE -> expected scanner
docs/remediation-log.md One row per finding, opened to validated-closed
docs/metrics.md         MTTD / MTTR / SLA definitions and your numbers
docs/triage-notes.md    False positives and accepted risks, with reasons
scripts/run-local-scans.sh   Semgrep + Trivy + ZAP via Docker, no installs
.github/workflows/security-scans.yml  CI: CodeQL, Semgrep, Trivy on push/PR
.github/dependabot.yml  SCA: NuGet + Docker + Actions updates
.github/ISSUE_TEMPLATE/vulnerability-finding.md  Ticket template w/ SLA table
Dockerfile              Intentionally outdated runtime patch for container findings
SECURITY.md             Scope and lab-safety rules
```

## What this demonstrates

- Administering and tuning multiple scanner types and reading their raw output
- Translating scan data into prioritized, developer-ready tickets
- Driving remediation to closure and validating fixes by rescan, not by claim
- Maintaining a clean audit trail suitable for SOC 2 / PCI style evidence review
- Reporting program metrics on a regular cadence
