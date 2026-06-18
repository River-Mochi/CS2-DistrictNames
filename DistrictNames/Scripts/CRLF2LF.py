cd ~/source/repos/CS2-RoadRailSpeeds

python - <<'PY'
from pathlib import Path

for path in Path("RoadRailSpeeds").rglob("*"):
    if not path.is_file():
        continue
    if path.suffix.lower() not in {".cs", ".csproj", ".xml", ".json", ".tsx", ".ts", ".css", ".md", ".ps1"}:
        continue

    data = path.read_bytes()
    if b"\0" in data:
        continue

    new_data = data.replace(b"\r\n", b"\n").replace(b"\r", b"\n")
    if new_data != data:
        path.write_bytes(new_data)
        print(path)
PY

git diff --check
