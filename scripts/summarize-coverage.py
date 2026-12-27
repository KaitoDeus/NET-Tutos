#!/usr/bin/env python3
"""Aggregate Cobertura XML coverage reports produced by dotnet test."""

from __future__ import annotations

import argparse
import glob
import json
import os
import sys
import xml.etree.ElementTree as ET
from dataclasses import dataclass


@dataclass
class AssemblyStats:
    name: str
    lines_valid: int = 0
    lines_covered: int = 0
    branches_valid: int = 0
    branches_covered: int = 0

    @property
    def line_pct(self) -> float:
        return (self.lines_covered / self.lines_valid * 100.0) if self.lines_valid else 0.0

    @property
    def branch_pct(self) -> float:
        return (self.branches_covered / self.branches_valid * 100.0) if self.branches_valid else 0.0


def merge_package_stats(target: dict[str, AssemblyStats], pkg: ET.Element) -> None:
    name = pkg.attrib.get("name", "unknown")
    # Deduplicate across multiple test projects by tracking max covered per package?
    # Better: aggregate by unique (filename, line number) in caller.
    if name not in target:
        target[name] = AssemblyStats(name=name)


def collect_coverage(results_dir: str) -> tuple[list[AssemblyStats], AssemblyStats]:
    files = sorted(glob.glob(os.path.join(results_dir, "**", "coverage.cobertura.xml"), recursive=True))
    if not files:
        raise FileNotFoundError(f"No coverage.cobertura.xml files found under {results_dir}")

    # Deduplicate per (package, filename, line_number) so overlapping test projects never double-count.
    line_hits: dict[tuple[str, str, str], int] = {}
    branch_hits: dict[tuple[str, str, str], tuple[int, int]] = {}
    packages_seen: set[str] = set()

    for path in files:
        root = ET.parse(path).getroot()
        for pkg in root.findall("./packages/package"):
            pkg_name = pkg.attrib.get("name", "unknown")
            if pkg_name.endswith(".Tests"):
                continue
            packages_seen.add(pkg_name)
            for cls in pkg.findall("./classes/class"):
                filename = cls.attrib.get("filename", "")
                normalized = filename.replace("\\", "/")
                if "/Migrations/" in normalized:
                    continue
                for line in cls.findall("./lines/line"):
                    num = line.attrib.get("number", "")
                    hits = int(line.attrib.get("hits", "0"))
                    key = (pkg_name, filename, num)
                    line_hits[key] = max(line_hits.get(key, 0), hits)

                    if line.attrib.get("branch", "false").lower() == "true":
                        cond = line.attrib.get("condition-coverage", "")
                        # Format: "50% (1/2)"
                        if "(" in cond and "/" in cond and ")" in cond:
                            inner = cond.split("(", 1)[1].split(")", 1)[0]
                            cov_s, tot_s = inner.split("/", 1)
                            cov_i, tot_i = int(cov_s), int(tot_s)
                            prev_cov, prev_tot = branch_hits.get(key, (0, tot_i))
                            branch_hits[key] = (max(prev_cov, cov_i), max(prev_tot, tot_i))

    per_pkg: dict[str, AssemblyStats] = {name: AssemblyStats(name=name) for name in sorted(packages_seen)}
    for (pkg_name, _, _), hits in line_hits.items():
        stats = per_pkg[pkg_name]
        stats.lines_valid += 1
        if hits > 0:
            stats.lines_covered += 1

    for (pkg_name, _, _), (cov_i, tot_i) in branch_hits.items():
        stats = per_pkg[pkg_name]
        stats.branches_covered += cov_i
        stats.branches_valid += tot_i

    total = AssemblyStats(name="TOTAL")
    for s in per_pkg.values():
        total.lines_valid += s.lines_valid
        total.lines_covered += s.lines_covered
        total.branches_valid += s.branches_valid
        total.branches_covered += s.branches_covered

    rows = sorted(per_pkg.values(), key=lambda x: x.name)
    return rows, total


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--results-dir", default="TestResults")
    parser.add_argument("--min-line-pct", type=float, default=0.0)
    parser.add_argument("--json-out", default="")
    parser.add_argument("--markdown-out", default="")
    args = parser.parse_args()

    rows, total = collect_coverage(args.results_dir)

    lines = [
        "| Assembly | Lines Covered / Total | Line % | Branches Covered / Total | Branch % |",
        "| :--- | :---: | :---: | :---: | :---: |",
    ]
    for r in rows:
        lines.append(
            f"| `{r.name}` | {r.lines_covered:,} / {r.lines_valid:,} | **{r.line_pct:.1f}%** | "
            f"{r.branches_covered:,} / {r.branches_valid:,} | {r.branch_pct:.1f}% |"
        )
    lines.append(
        f"| **TOTAL (deduped)** | **{total.lines_covered:,} / {total.lines_valid:,}** | **{total.line_pct:.1f}%** | "
        f"**{total.branches_covered:,} / {total.branches_valid:,}** | **{total.branch_pct:.1f}%** |"
    )
    table = "\n".join(lines)
    print(table)

    if args.markdown_out:
        os.makedirs(os.path.dirname(args.markdown_out) or ".", exist_ok=True)
        with open(args.markdown_out, "w", encoding="utf-8") as fh:
            fh.write(table + "\n")

    if args.json_out:
        os.makedirs(os.path.dirname(args.json_out) or ".", exist_ok=True)
        payload = {
            "total": {
                "linesCovered": total.lines_covered,
                "linesValid": total.lines_valid,
                "linePct": round(total.line_pct, 2),
                "branchesCovered": total.branches_covered,
                "branchesValid": total.branches_valid,
                "branchPct": round(total.branch_pct, 2),
            },
            "assemblies": [
                {
                    "name": r.name,
                    "linesCovered": r.lines_covered,
                    "linesValid": r.lines_valid,
                    "linePct": round(r.line_pct, 2),
                    "branchesCovered": r.branches_covered,
                    "branchesValid": r.branches_valid,
                    "branchPct": round(r.branch_pct, 2),
                }
                for r in rows
            ],
        }
        with open(args.json_out, "w", encoding="utf-8") as fh:
            json.dump(payload, fh, indent=2)

    if args.min_line_pct > 0 and total.line_pct < args.min_line_pct:
        print(
            f"\nERROR: Deduplicated line coverage {total.line_pct:.1f}% is below threshold {args.min_line_pct:.1f}%.",
            file=sys.stderr,
        )
        return 1
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
