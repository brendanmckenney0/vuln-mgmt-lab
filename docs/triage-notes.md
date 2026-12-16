# Triage notes

Every scanner finding that does NOT become a remediation ticket gets an
entry here, with a reason a reviewer can check. "Ignored it" is not a reason.

## False positives

| Date | Scanner | Finding as reported | Why it is a false positive |
|---|---|---|---|
| | | | |

## Accepted risks

| Date | Finding | Risk accepted | Compensating factor | Review / expiry date |
|---|---|---|---|---|
| | | | | |

## Scanner misses (found by manual review)

| Date | Finding | How found | Added to seeded list / ticket? |
|---|---|---|---|
| 2026-12-16 | Stock Semgrep (p/default, p/csharp, p/security-audit) reported 0 findings, missing the seeded SQL injection and hardcoded key in this minimal-API code style | Manual curl exploit + code read | Yes — custom rules written in rules/semgrep-local.yml; they catch the SQL concat, hardcoded key, and plaintext password compare |
| 2026-12-16 | Trivy secrets scan reported 0 secrets, missing the hardcoded admin key constant | Code read + curl (key works) | Yes — VULN-005; lesson recorded below |

---

## Baseline run — 2026-12-16 (run by Muse in the sandbox; Brendan re-runs on his Mac)

Tools actually run: dotnet build (NuGet audit), Trivy 0.77.0 fs scan,
Semgrep 1.189.0 (p/default, p/csharp, p/security-audit, and
rules/semgrep-local.yml), manual curl tests against the running API.
Not run: OWASP ZAP and Trivy image scan (no Docker in the sandbox).

### Confirmed findings (evidence)

- **VULN-001 SQL injection — CONFIRMED by exploit.** Normal search for
  "Ada" returns 1 resident; `name=' OR '1'='1` returned all 3.
- **VULN-002 Reflected XSS — CONFIRMED.** `/welcome?name=<script>...`
  returned the script tag unencoded in the HTML response.
- **VULN-005/006 Hardcoded key + broken access control — CONFIRMED.**
  `/api/admin/export` returns 401 without the header and 200 with the
  key published in source control.
- **VULN-007 Missing security headers — CONFIRMED.** /health response
  headers were Content-Type, Date, Server, Transfer-Encoding only.
- **VULN-003/004 Outdated packages — CONFIRMED by two tools.** NuGet
  audit during build (NU1903 high, Newtonsoft.Json 12.0.3; NU1902
  moderate, Jwt 6.8.0) and Trivy (CVE-2024-21907 HIGH Newtonsoft;
  CVE-2024-21319 MEDIUM IdentityModel family).
- **VULN-010 Plaintext password storage — CONFIRMED** by local Semgrep
  rule and code read.

### The lesson of the baseline

A clean scanner report means "no rule matched," not "no
vulnerability." Two different tools missed a hardcoded credential, and
a flagship SAST tool missed a textbook SQL injection, in code written
to be caught. Coverage has to be validated against known-bad code —
which is exactly what this lab is for.

### Duplicates merged

- CVE-2024-21319 appears twice in Trivy output (System.IdentityModel
  .Tokens.Jwt and Microsoft.IdentityModel.JsonWebTokens, both 6.8.0).
  One root cause, one ticket (VULN-004).
- Newtonsoft.Json flagged by NuGet (GHSA-5crp-9r3c-p9vr) and Trivy
  (CVE-2024-21907): same package, same upgrade, one ticket (VULN-003).
  Dedupe on package + fixed version, not on advisory ID.

### Unseeded finding (nobody planted this one)

- **SQLitePCLRaw.lib.e_sqlite3 2.1.6, CVE-2025-6965, HIGH** — a
  transitive dependency of Microsoft.Data.Sqlite 8.0.0, found by Trivy.
  Triage call: present and real; exploitability in this app is low
  (the CVE needs conditions this API does not expose), fix is to
  update Microsoft.Data.Sqlite to a current 8.0.x patch. Tracked as
  UNSEEDED-001 in the remediation log. Real programs find things
  nobody planted; this is the most realistic finding in the baseline.

### Scan hygiene note

Trivy scanned the build output (bin/.../VulnLab.Api.deps.json) because
the project has no packages.lock.json. Findings are valid, but a real
program enables lock-file mode (RestorePackagesWithLockFile) so SCA
scans the declared dependency graph, not whatever is in bin/.

### Not yet scanned

- **VULN-008 container runtime patch level** — needs `trivy image`;
  no Docker in the sandbox. Runs on Brendan's Mac.
- **VULN-009 verbose errors** — visible in code (search endpoint
  returns ex.ToString() via Results.Problem); runtime confirmation
  pending a ZAP run or a forced exception via curl.
