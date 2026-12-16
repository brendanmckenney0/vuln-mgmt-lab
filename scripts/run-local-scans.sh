#!/usr/bin/env bash
# Run the local scanner stack via Docker — no scanner installs needed.
# Prereqs: Docker Desktop running. For the ZAP step, the API must be
# running first:  dotnet run --project src/VulnLab.Api   (port 5080)
#
# Output: scan-results/  (gitignored)
#   semgrep.txt / semgrep.sarif
#   trivy-fs.txt           (dependencies, secrets, misconfig in the repo)
#   trivy-image.txt        (the built lab image)
#   zap-baseline.html      (DAST baseline against the running API)
set -uo pipefail
cd "$(dirname "$0")/.."
mkdir -p scan-results

echo "== Semgrep (SAST) =="
docker run --rm -v "$PWD:/src" -w /src semgrep/semgrep \
  semgrep scan --config p/default --config p/csharp \
  --text --output /src/scan-results/semgrep.txt src/ || true
# Local custom rules: the stock rulesets above missed this codebase's
# seeded SQL injection and hardcoded key on 2026-12-16 (see
# docs/triage-notes.md). rules/semgrep-local.yml closes that gap.
docker run --rm -v "$PWD:/src" -w /src semgrep/semgrep \
  semgrep scan --config rules/semgrep-local.yml \
  --text --output /src/scan-results/semgrep-local.txt src/ || true
docker run --rm -v "$PWD:/src" -w /src semgrep/semgrep \
  semgrep scan --config p/default --config p/csharp \
  --sarif --output /src/scan-results/semgrep.sarif src/ || true

echo "== Trivy filesystem (SCA / secrets / misconfig) =="
docker run --rm -v "$PWD:/repo" aquasec/trivy:latest fs /repo \
  --severity CRITICAL,HIGH,MEDIUM,LOW \
  --output /repo/scan-results/trivy-fs.txt || true

echo "== Trivy image (container) =="
docker build -t vulnlab:local . && \
docker run --rm -v /var/run/docker.sock:/var/run/docker.sock \
  aquasec/trivy:latest image vulnlab:local \
  --severity CRITICAL,HIGH,MEDIUM,LOW | tee scan-results/trivy-image.txt || true

echo "== OWASP ZAP baseline (DAST) =="
if curl -s -o /dev/null http://localhost:5080/health; then
  docker run --rm -v "$PWD/scan-results:/zap/wrk" \
    ghcr.io/zaproxy/zaproxy:stable zap-baseline.py \
    -t http://host.docker.internal:5080 -r zap-baseline.html || true
else
  echo "API not reachable on http://localhost:5080 — start it first:"
  echo "  dotnet run --project src/VulnLab.Api"
  echo "Skipping ZAP."
fi

echo
echo "Done. Raw output in scan-results/. Next step: docs/START-HERE.md, triage."
ls -la scan-results/
