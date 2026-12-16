# Remediation log

One row per unique finding. This log is the audit trail: if it is not in
here, it did not happen. Keep rows after closure; never delete a row.

Status values: Open / In Progress / Validated-Closed / False Positive / Accepted Risk

| ID | Finding | Source(s) | Severity | CWE | Ticket | Opened | SLA due | Closed | Days open | Inside SLA | Status | Rescan evidence |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| VULN-001 | SQL injection in resident search | Semgrep (local rule), manual curl exploit | Critical | CWE-89 | TBD (GitHub issue on push) | 2026-12-16 | 2026-12-23 | | | | Open | |
| VULN-002 | Reflected XSS on /welcome | Manual curl | Medium | CWE-79 | TBD | 2026-12-16 | 2027-03-16 | | | | Open | |
| VULN-003 | Newtonsoft.Json 12.0.3 outdated (CVE-2024-21907 / GHSA-5crp-9r3c-p9vr) | Trivy, NuGet audit | High | CWE-1104 | TBD | 2026-12-16 | 2027-01-15 | | | | Open | |
| VULN-004 | IdentityModel/Jwt 6.8.0 outdated (CVE-2024-21319; deduped across 2 packages) | Trivy, NuGet audit | Medium | CWE-1104 | TBD | 2026-12-16 | 2027-03-16 | | | | Open | |
| VULN-005 | Hardcoded admin key in source | Semgrep (local rule), code read | High | CWE-798 | TBD | 2026-12-16 | 2027-01-15 | | | | Open | |
| VULN-006 | Admin export relies on shared static key (broken access control) | Manual curl (401 without, 200 with key) | High | CWE-862 | TBD | 2026-12-16 | 2027-01-15 | | | | Open | |
| VULN-007 | Missing security headers | Manual curl header check | Low | CWE-693 | TBD | 2026-12-16 | 2027-06-14 | | | | Open | |
| VULN-008 | Container runtime on old patch level (aspnet:8.0.0) | Pending — trivy image, no Docker in sandbox | Medium | CWE-1104 | TBD | | | | | | Open | Scan pending on Mac |
| VULN-009 | Verbose error details returned to caller | Code review (runtime confirm pending ZAP) | Low | CWE-209 | TBD | 2026-12-16 | 2027-06-14 | | | | Open | |
| VULN-010 | Plaintext password storage / comparison | Semgrep (local rule), code read | High | CWE-256 | TBD | 2026-12-16 | 2027-01-15 | | | | Open | |
| UNSEEDED-001 | SQLitePCLRaw.lib.e_sqlite3 2.1.6 (CVE-2025-6965), transitive via Microsoft.Data.Sqlite 8.0.0 | Trivy | High | CWE-190 | TBD | 2026-12-16 | 2027-01-15 | | | | Open | Not planted — real transitive finding; see triage notes |

## Summary counts (baseline, 2026-12-16)

| Severity | Found | Confirmed | False positive | Accepted risk | Validated-closed | Still open |
|---|---|---|---|---|---|---|
| Critical | 1 | 1 | 0 | 0 | 0 | 1 |
| High | 5 | 5 | 0 | 0 | 0 | 5 |
| Medium | 3 | 2 | 0 | 0 | 0 | 3 |
| Low | 2 | 2 | 0 | 0 | 0 | 2 |
