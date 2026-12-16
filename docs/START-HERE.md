# START HERE — Weekend Runbook

Goal for Weekend 1: scan everything, triage honestly, file real tickets.
Goal for Weekend 2: fix, rescan, close tickets on proof, publish metrics.

Do not fix anything in Weekend 1. A real program records the baseline first.

## Status note (2026-12-16)

The baseline is already verified: Muse built the app (clean, 0 errors),
ran it, exercised the seeded flaws with curl, and ran Trivy + Semgrep in
the sandbox. Results are recorded in `docs/triage-notes.md` and
`docs/remediation-log.md` (11 findings: 1 Critical, 5 High, 3 Medium,
2 Low — all Open, SLA clock started 2026-12-16, Critical due 2026-12-23).
Still outstanding for your Mac, because the sandbox has no Docker:
the **ZAP scan**, the **Trivy image scan** (VULN-008), and the GitHub
issues for each finding (the log's Ticket column). Do those first, then
Weekend 2 fixes.

## Before you start (Mac)

- [ ] Install .NET 8 SDK: `brew install dotnet@8` (or the Microsoft installer)
- [ ] Install Docker Desktop, start it
- [ ] `gh repo create` a **private** repo first while you learn; flip to public
      only after the fixes are in and the README results table is filled in
- [x] Confirm the API runs: `dotnet run --project src/VulnLab.Api`
      and `curl http://localhost:5080/health` — verified 2026-12-16,
      but re-run it yourself once so your machine is proven too

## Weekend 1 — Scan and triage

### 1. Run the local scanners (about 30 min)

```bash
./scripts/run-local-scans.sh
# Output lands in scan-results/ (gitignored): semgrep, trivy-fs, trivy-image, zap
```

In GitHub, also enable: Settings -> Code security -> CodeQL, Dependabot alerts,
and Dependabot security updates. Push once and read the first Actions run of
`.github/workflows/security-scans.yml`.

### 2. Build the raw findings list (about 1 hour)

Combine all scanner output into `docs/remediation-log.md`, one row per
*unique* issue (the same flaw found by 3 scanners is 1 row, 3 sources).
Use `docs/seeded-vulnerabilities.md` only to check you did not miss a class,
not to copy findings you did not actually get from a scanner.

### 3. Triage (about 1 hour — this is the skill the job tests)

For every row decide: **Confirmed / False positive / Accepted risk**
Write the reason in `docs/triage-notes.md`. Examples of good reasons:
"False positive: input is an int route parameter, not user-controlled string."
"Accepted risk (lab only): self-signed cert on localhost, expires with lab."

### 4. Prioritize and ticket (about 1 hour)

Score confirmed findings: Critical / High / Medium / Low (CVSS as a guide,
exploitability and exposure as the tiebreakers). Open one GitHub Issue per
confirmed finding using the Vulnerability Finding template. SLA clock starts
at the ticket date: Critical 7d, High 30d, Medium 90d, Low 180d.

End of Weekend 1 check: baseline counts in the README table are filled in,
every confirmed finding has a ticket, every non-finding has a written reason.

## Weekend 2 — Fix and prove it

### 5. Fix in priority order

Work Critical -> High -> Medium. Each fix gets its own branch and PR
(`fix/VULN-001-parameterize-query` etc.), referencing its ticket.
`docs/seeded-vulnerabilities.md` lists the intended fix pattern per flaw.
Keep the `VULN-00x` comment but change it to `FIXED VULN-00x: <how>`.

### 6. Rescan and close

Rerun `./scripts/run-local-scans.sh` and the CI pipeline on the PR.
A ticket closes only when the rescan no longer reports the finding
(or a targeted ZAP/CodeQL query confirms it). Paste the rescan evidence
link into the ticket and the remediation log. No rescan, no closure.

### 7. Publish metrics

Fill in `docs/metrics.md` and the README results table:
total by severity before/after, MTTD, MTTR, % inside SLA, top recurring
theme (for example "outdated dependencies caused half the Highs").
Then flip the repo public and add it to LinkedIn Featured / Projects.

## If you get stuck

- Scanner reports nothing: check `docs/seeded-vulnerabilities.md` — did the
  app actually build/run, and did ZAP reach it at the right port?
- Scanner reports 200 things: normal. Deduplicate first, triage second.
  Most of the count is usually Low/Info noise. Say so in triage notes.
- A fix breaks the app: that is realistic. Note it in the ticket, adjust,
  and keep the audit trail. Do not quietly delete the ticket.
