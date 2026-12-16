# Scope and lab safety

This repository is a personal learning lab.

- The application in `src/VulnLab.Api/` is **intentionally vulnerable**.
  Run it only on localhost or a private network you own and control.
  Never deploy it to a public URL, even "just for a quick test".
- Only scan systems, containers, and code that you own.
  Never run any scanner, script, or workflow from this repo against
  employer systems, employer code, or any third-party system.
- No employer data, credentials, or code belongs in this repo, ever.
- If you host any part of this lab in a personal cloud tenant, restrict it
  by IP, use a throwaway subscription/resource group, and tear it down
  when you are done.

Findings in this lab are for education. The remediation log and metrics
are the deliverable, not the vulnerable app itself.
