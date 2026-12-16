# Seeded vulnerabilities — answer key

Use this to sanity-check scanner coverage, not as a substitute for real findings.
Every flaw is marked in code with its `VULN-00x` id.

| ID | Flaw | Location | CWE | Expected detection | Intended fix |
|---|---|---|---|---|---|
| VULN-001 | SQL injection: user input concatenated into SQL | `Program.cs` — `GET /api/residents/search` | CWE-89 | Semgrep (local rules — stock rulesets missed it, verified 2026-12-16), CodeQL, ZAP | Parameterize the query (`$name` parameter, no string concat) |
| VULN-002 | Reflected XSS: `name` returned unencoded as HTML | `Program.cs` — `GET /welcome` | CWE-79 | ZAP, Semgrep | Return plain text / JSON, or HTML-encode output; set content type correctly |
| VULN-003 | Outdated vulnerable NuGet package (Newtonsoft.Json 12.0.3) | `VulnLab.Api.csproj` | CWE-1104 | Dependabot, Trivy (fs) | Upgrade to a current supported version |
| VULN-004 | Outdated vulnerable JWT library (System.IdentityModel.Tokens.Jwt 6.8.0) | `VulnLab.Api.csproj` | CWE-1104 | Dependabot, Trivy (fs) | Upgrade to current version |
| VULN-005 | Hardcoded API key / credential in source | `Program.cs` — `AdminKey` constant | CWE-798 | Semgrep (local rules — stock rulesets AND Trivy secrets both missed it, verified 2026-12-16), CodeQL | Move to environment variable / user secrets, rotate the lab value |
| VULN-006 | Broken access control: admin endpoint checks a guessable static header only, no auth | `Program.cs` — `GET /api/admin/export` | CWE-862 / CWE-287 | Manual review, ZAP (with context) | Require real authentication + authorization (even a JWT in the lab) |
| VULN-007 | Missing security headers (no HSTS, X-Content-Type-Options, frame, or CSP headers) | App pipeline (absence) | CWE-693 | ZAP | Add a headers middleware with sensible defaults |
| VULN-008 | Outdated container runtime patch level (ASP.NET Core 8.0.0) with known OS/package CVEs | `Dockerfile` | CWE-1104 | Trivy (image) | Move to a current supported runtime image, rebuild, rescan |
| VULN-009 | Verbose error / stack trace returned to client | `Program.cs` — exception handler returns `ex.Message` + stack | CWE-209 | ZAP, manual | Generic error response to client, full detail only in server logs |
| VULN-010 | Weak password storage demo: plaintext comparison, no hashing | `Program.cs` — `POST /api/login` (lab users) | CWE-256 | Semgrep (local rules), manual | Hash with a proper KDF (e.g. ASP.NET Core Identity password hasher / PBKDF2) |

Notes:
- Scanners will also find things that are NOT on this list. Triage those for real.
- Scanners will miss some of these (VULN-006 and VULN-010 are classically
  under-detected). Writing up "scanner missed X, found by manual review" in
  triage notes is a strength, not a failure — it is exactly what happens at work.
