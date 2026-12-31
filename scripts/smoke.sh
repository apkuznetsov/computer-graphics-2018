#!/usr/bin/env bash
# Smoke check for the web demos: cold restore, build, test gate, publish,
# static-serve probe of all three apps (base href + boot loader fetch).
set -euo pipefail

export DOTNET_CLI_UI_LANGUAGE=en

if ! command -v dotnet >/dev/null 2>&1; then
  for candidate in /opt/homebrew/opt/dotnet/libexec /opt/homebrew/opt/dotnet@10/libexec "$HOME/.local/dotnet"; do
    if [ -x "$candidate/dotnet" ]; then
      export DOTNET_ROOT="$candidate"
      export PATH="$candidate:$PATH"
      break
    fi
  done
fi

command -v dotnet >/dev/null 2>&1 || { echo "smoke: dotnet SDK not found" >&2; exit 1; }

ROOT=$(cd "$(dirname "$0")/.." && pwd -P)
# resolve symlinks (/tmp -> /private/tmp on macOS): duplicate project paths
# make MSBuild treat the same csproj as two nodes and razor gen races fail
WORK=$(mktemp -d)
WORK=$(cd "$WORK" && pwd -P)
MIN_TESTS=${MIN_TESTS:-39}
# random free-ish port: parallel conversations must not collide on a fixed one
PORT=${PORT:-$((20000 + RANDOM % 20000))}

echo "[smoke] restore (isolated cache: $WORK/nuget)"
# one retry: SDK graph-restore can race writing project.nuget.cache (transient)
dotnet restore "$ROOT/web/Web.slnx" --packages "$WORK/nuget" || dotnet restore "$ROOT/web/Web.slnx" --packages "$WORK/nuget"

echo "[smoke] build"
dotnet build "$ROOT/web/Web.slnx" -c Release --no-restore

echo "[smoke] test (gate: at least $MIN_TESTS)"
OUT=$(dotnet test "$ROOT/web/Web.slnx" -c Release --no-build --nologo)
printf '%s\n' "$OUT" | tail -1
TOTAL=$(printf '%s\n' "$OUT" | grep -oE 'Total:[[:space:]]*[0-9]+' | tail -1 | grep -oE '[0-9]+' || true)
if [ "${TOTAL:-0}" -lt "$MIN_TESTS" ]; then
  echo "smoke: FAIL (tests $TOTAL < $MIN_TESTS)" >&2
  exit 1
fi
echo "[smoke] tests: $TOTAL"

echo "[smoke] publish demos (Blazor WASM needs full publish pipeline, no --no-build)"
for n in FractalTrees ImageProcessing Painting; do
  dotnet publish "$ROOT/web/Web.$n" -c Release -o "$WORK/pub/$n" >/dev/null
done

mkdir -p "$WORK/site/lab-02-fractal-trees" "$WORK/site/lab-03-painting" "$WORK/site/lab-04-image-processing"
cp -R "$WORK/pub/FractalTrees/wwwroot/." "$WORK/site/lab-02-fractal-trees/"
cp -R "$WORK/pub/Painting/wwwroot/." "$WORK/site/lab-03-painting/"
cp -R "$WORK/pub/ImageProcessing/wwwroot/." "$WORK/site/lab-04-image-processing/"

fail() {
  kill "$SRV" 2>/dev/null || true
  rm -rf "$WORK"
  echo "smoke: FAIL ($1)" >&2
  exit 1
}

echo "[smoke] static serve on :$PORT"
(cd "$WORK/site" && python3 -m http.server "$PORT" >/dev/null 2>&1) &
SRV=$!
i=0
until curl -fsS -o /dev/null "http://127.0.0.1:$PORT/lab-02-fractal-trees/"; do
  i=$((i + 1))
  [ "$i" -ge 10 ] && fail "server not answering on :$PORT"
  sleep 1
done

for page in lab-02-fractal-trees lab-03-painting lab-04-image-processing; do
  HTML=$(curl -fsS "http://127.0.0.1:$PORT/$page/") || fail "$page index fetch"
  printf '%s' "$HTML" | grep -q '<base href="./"' || fail "$page base href"
  # net10 template references blazor.webassembly.js via import map -> hashed file on disk;
  # accept if ANY referenced loader variant is fetchable.
  ok=""
  for LOADER in $(printf '%s' "$HTML" | grep -oE '_framework/blazor\.webassembly[^"]*\.js' | sort -u); do
    if curl -fsS -o /dev/null "http://127.0.0.1:$PORT/$page/$LOADER"; then ok="yes"; break; fi
  done
  [ -n "$ok" ] || fail "$page loader fetch"
  echo "[smoke] $page ok"
done

kill "$SRV" 2>/dev/null || true
rm -rf "$WORK"
echo "[smoke] PASS"
