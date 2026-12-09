#!/usr/bin/env bash
# Run from a checked-out Git repository with the pinned SDK, wasm-tools and Playwright installed.
set -euo pipefail
root="$(cd "$(dirname "$0")" && pwd)"
repo="$(git -C "$root" rev-parse --show-toplevel)"
out="$root/evidence/modes"
mkdir -p "$out"
scratch="$(mktemp -d)"
trap 'rm -rf "$scratch"' EXIT
cd "$root"
dotnet --info > "$out/dotnet-info.txt"
dotnet workload list > "$out/workloads.txt"
git -C "$repo" rev-parse HEAD > "$out/source-sha.txt"
lscpu > "$out/cpu.txt"
python oracle.py | tee "$out/oracle.txt"
dotnet build Headless -c Release
dotnet run --project Headless -c Release --no-build > "$out/headless.txt"
for mode in il aot; do
  mkdir -p "$scratch/$mode" "$out/$mode"
  git -C "$repo" archive HEAD experiments/p05-runtime | tar -xf - -C "$scratch/$mode"
  (
    cd "$scratch/$mode/experiments/p05-runtime"
    aot=false
    if [[ "$mode" == aot ]]; then aot=true; fi
    start="$(date +%s%N)"
    dotnet publish Browser -c Release -p:RunAOTCompilation="$aot" -o site-build | tee "$out/$mode/publish.log"
    end="$(date +%s%N)"
    python -c 'import sys; print((int(sys.argv[2])-int(sys.argv[1]))/1e9)' "$start" "$end" > "$out/$mode/publish-seconds.txt"
    mkdir -p site/Aetherion evidence
    cp -a site-build/wwwroot/. site/Aetherion/
    touch site/Aetherion/.nojekyll
    cp "$out/headless.txt" evidence/headless.txt
  )
done
# Separate fresh browser processes, alternating order to reduce order bias.
for trial in 1 2 3; do
  order=(il aot)
  if [[ "$trial" == 2 ]]; then order=(aot il); fi
  for mode in "${order[@]}"; do
    (
      cd "$scratch/$mode/experiments/p05-runtime"
      python verify.py
      cp evidence/comparison.json "$out/$mode/trial-$trial.json"
      cp evidence/browser.txt "$out/$mode/browser-$trial.txt"
    )
  done
done
python "$root/compare-modes.py" "$out" | tee "$out/summary.json"
