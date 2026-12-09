"""Fetch the pinned official Linux x64 SDK and check the published SHA-512."""
import hashlib
import json
import pathlib
import sys
import urllib.request

version, destination = sys.argv[1:]
out = pathlib.Path(destination)
out.mkdir(parents=True, exist_ok=True)
metadata_url = "https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json"
with urllib.request.urlopen(metadata_url, timeout=60) as response:
    metadata = json.load(response)
candidates = [sdk for release in metadata["releases"]
              for sdk in release.get("sdks", [release.get("sdk", {})])
              if sdk and sdk.get("version") == version]
files = [entry for sdk in candidates for entry in sdk["files"]
         if entry.get("rid") == "linux-x64" and entry["name"].endswith(".tar.gz")]
assert files, f"SDK {version} Linux x64 not found"
entry = files[0]
assert entry["url"].startswith("https://builds.dotnet.microsoft.com/")
archive = out / "sdk.tar.gz"
digest = hashlib.sha512()
with urllib.request.urlopen(entry["url"], timeout=180) as response, archive.open("wb") as target:
    while block := response.read(1024 * 1024):
        target.write(block)
        digest.update(block)
assert digest.hexdigest() == entry["hash"].lower(), "SDK checksum mismatch"
(out / "sdk.sha512").write_text(f"{digest.hexdigest()}  sdk.tar.gz\n", encoding="ascii")
(out / "sdk-provenance.json").write_text(json.dumps({
    "version": version, "metadata": metadata_url, "file": entry
}, indent=2) + "\n", encoding="utf-8")
print("Official SDK verified", version, archive.stat().st_size)
