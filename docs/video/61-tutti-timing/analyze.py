"""Recompute the frozen case study. Run from the repository root."""
import csv
import json
import statistics as stats
import subprocess
from datetime import datetime
from pathlib import Path

folder = Path(__file__).resolve().parent
with (folder / "jobs.csv").open(encoding="utf8") as stream:
    jobs = list(csv.DictReader(stream))
assert [int(job["episode"]) for job in jobs] == list(range(1, 18))
durations = [float(j["seconds"]) for j in jobs]
tokens = [int(j["reported_output_tokens"]) for j in jobs]


def stamp(value):
    return datetime.strptime(value, "%H:%M:%S.%f")


gaps = [(stamp(b["start"]) - stamp(a["end"])).total_seconds()
        for a, b in zip(jobs, jobs[1:]) if b["episode"] not in ("7", "13")]
print("Successful jobs in seconds, mean and median", stats.mean(durations), stats.median(durations))
print("Ordinary gaps in seconds, n, sum, median and max", len(gaps), sum(gaps), stats.median(gaps), max(gaps))
print("Pearson r for duration and reported output tokens", stats.correlation(durations, tokens))

revision = "0dc1b14cf4046912426e516406f1bed4b5a2f3c0"


def git(*args):
    return subprocess.check_output(["git", *args], encoding="utf8")


files = git("ls-tree", "-r", "--name-only", revision, "docs/video").splitlines()
for first, last in [(1, 17), (25, 45)]:
    measures = []
    for number in range(first, last + 1):
        prefix = f"docs/video/{number:02d}-"
        path, = [p for p in files if p.startswith(prefix) and p.endswith("/timing.json")]
        shots = json.loads(git("show", f"{revision}:{path}"))
        images = sum(p.startswith(prefix) and p.endswith(".png") and p.count("/") == 3 for p in files)
        measures.append((shots[-1]["out"], len(shots), sum(len(s["cues"]) for s in shots), images))
    print(first, last, "medians for seconds, shots, cues and PNGs", list(map(stats.median, zip(*measures))))

log = git("log", "--no-merges", "--format=%at %s", revision, "--", "docs/video")
times = [int(line.split()[0]) for line in log.splitlines()
         if any(f" Publish Tutti Bot journey {n}-" in line for n in range(25, 46))]
assert len(times) == 21
print("Mean commit spacing in seconds", (max(times) - min(times)) / (len(times) - 1))
