"""Replay finished film inputs in a disposable checkout with configured video dependencies."""
import json
import shutil
import subprocess
import sys
import tempfile
import time
from pathlib import Path

cache = Path("tools/video/.cache")
cache.mkdir(exist_ok=True)
print("Existing line cache entries", len(list(cache.glob("*.wav"))))
with tempfile.TemporaryDirectory(dir=cache) as tmp:
    for number in (16, 25):
        source, = Path("docs/video").glob(f"{number}-*")
        target = Path(tmp) / source.name
        shutil.copytree(source, target)
        for trial in (1, 2):
            start = time.perf_counter()
            subprocess.run([sys.executable, "tools/video/film.py", "render", str(target)], check=True)
            elapsed = time.perf_counter() - start
            duration = json.loads((target / "timing.json").read_text(encoding="utf8"))[-1]["out"]
            print(number, trial, round(elapsed, 2), duration, flush=True)
