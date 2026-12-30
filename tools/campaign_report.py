"""Summarize the tested extraction path, not live player telemetry."""
import re
import sys
from pathlib import Path


def report(path):
    log = path.read_text(encoding="utf-8", errors="replace")
    checkpoints = [(int(z), int(runs)) for z, runs in re.findall(
        r"CHECK district-(\d+)-run-(\d+) PASS", log)]
    if [z for z, _ in checkpoints] != list(range(6)) or "CHECK campaign PASS" not in log:
        raise ValueError("Incomplete campaign")
    last = 0
    print("ACT,successful_raids,cumulative")
    for zone, total in checkpoints:
        if total <= last:
            raise ValueError("Invalid district progression")
        print(zone + 1, total - last, total, sep=",")
        last = total


if __name__ == "__main__":
    report(Path(sys.argv[1] if len(sys.argv) > 1 else "raid.log"))
