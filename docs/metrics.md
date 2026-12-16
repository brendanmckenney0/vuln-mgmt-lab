# Program metrics

Definitions first, numbers second. Same definitions every cycle, or the
trend line is meaningless.

## Definitions

- **MTTD (mean time to detect):** time from a finding being introduced
  (or the lab cycle start, for cycle 1) to the scan that first reported it.
  In this lab, report it as scan cadence: how often scans run and how long
  after introduction a seeded flaw was first caught.
- **MTTR (mean time to remediate):** average days from ticket Opened to
  Validated-Closed (rescan proof), across closed findings in the cycle.
- **SLA compliance:** % of closed findings validated-closed on or before
  their SLA due date. SLA by severity: Critical 7d, High 30d, Medium 90d,
  Low 180d.
- **Aging:** count of open findings past SLA due, by severity. The number
  leadership actually asks about.

## Cycle 1 (fill in)

| Metric | Value | Notes |
|---|---|---|
| Scan cadence | On push/PR + manual local run | |
| MTTD | TBD | |
| MTTR — Critical | TBD | |
| MTTR — High | TBD | |
| MTTR — all | TBD | |
| SLA compliance | TBD % | |
| Open past SLA at cycle end | TBD | |
| Top recurring theme | TBD | e.g. outdated dependencies, missing headers |

## Cycle notes

- What the scanners caught well:
- What the scanners missed (found manually):
- What you would tune next cycle (rules, schedules, false-positive patterns):
