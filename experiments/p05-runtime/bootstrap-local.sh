#!/usr/bin/env bash
# Run from the extracted experiment source, passing a directory of downloaded artifact files.
set -euo pipefail
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
transfer="$(realpath "${1:?transfer artifact directory required}")"
root="$(cd "$(dirname "$0")" && pwd)"
workspace="$(realpath -m "${2:-$root/.local}")"
mkdir -p "$workspace" "$root/evidence"
cd "$transfer"
sha256sum -c parts.sha256
cat part-* > "$workspace/transfer.tar"
cd "$workspace"
tar -xf transfer.tar
sha512sum -c sdk.sha512
sha256sum -c packages.sha256
mkdir -p dotnet packages empty-source runtime
chmod 700 runtime
export XDG_RUNTIME_DIR="$workspace/runtime"
tar -xzf sdk.tar.gz -C dotnet
tar -xzf packages.tar.gz -C packages
export DOTNET_ROOT="$workspace/dotnet" PATH="$workspace/dotnet:$PATH"
export NUGET_PACKAGES="$workspace/packages" DOTNET_CLI_HOME="$workspace/cli"
cd "$root"
dotnet --info | tee evidence/local-dotnet-info.txt
python oracle.py | tee evidence/oracle.txt
for project in Headless Browser; do
  dotnet restore "$project" --source "$workspace/empty-source" -p:NuGetAudit=false
done
dotnet build Headless -c Release --no-restore
dotnet run --project Headless -c Release --no-build --no-restore | tee evidence/headless.txt
dotnet publish Browser -c Release --no-restore -o "$workspace/site-build"
mkdir -p site/Aetherion
cp -a "$workspace/site-build/wwwroot/." site/Aetherion/
touch site/Aetherion/.nojekyll
case "${P05_LOCAL_BROWSER:-skip}" in
  skip) echo "Local browser skipped; verify GitHub browser evidence separately." ;;
  run) CHROMIUM_EXECUTABLE="${CHROMIUM_EXECUTABLE:-$(command -v chromium)}" python verify.py ;;
  *) echo "Invalid P05_LOCAL_BROWSER value" >&2; exit 2 ;;
esac
