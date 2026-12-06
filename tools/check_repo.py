#!/usr/bin/env python3
"""Lightweight repository hygiene checks using only the Python standard library."""

from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parents[1]
REQUIRED_FILES = (
    "README.md", "AGENTS.md", "CONTRIBUTING.md",
    "docs/DEVELOPMENT-WORKFLOW.md", "docs/QUALITY-GATES.md",
    "docs/DECISIONS/ADR-TEMPLATE.md", ".editorconfig", ".gitattributes",
    ".gitignore", ".github/workflows/ci.yml", ".github/pull_request_template.md",
    ".github/ISSUE_TEMPLATE/feature.yml", ".github/ISSUE_TEMPLATE/bug.yml",
    ".github/ISSUE_TEMPLATE/task.yml", "tools/check_repo.py",
)
TEXT_SUFFIXES = {
    ".md", ".py", ".yml", ".yaml", ".json", ".toml", ".txt", ".cs",
    ".gd", ".tscn", ".tres", ".cfg", ".ini",
}
CONFLICT_MARKERS = (
    re.compile(r"^<<<<<<<(?:\s|$)"),
    re.compile(r"^=======$"),
    re.compile(r"^>>>>>>>(?:\s|$)"),
)
LINK_RE = re.compile(r"(?<!!)\[[^\]]*\]\(([^)]+)\)|!\[[^\]]*\]\(([^)]+)\)")
HEADING_RE = re.compile(r"^#{1,6}\s+(.+?)\s*#*\s*$")


def text_files() -> list[Path]:
    excluded = {".git", ".godot", "bin", "obj", ".venv", "venv", "__pycache__", "node_modules"}
    return sorted(
        path for path in ROOT.rglob("*")
        if path.is_file()
        and not any(part in excluded for part in path.relative_to(ROOT).parts)
        and (path.suffix.lower() in TEXT_SUFFIXES or path.name in {"Dockerfile", "Makefile", ".editorconfig"})
    )


def slug(value: str) -> str:
    value = re.sub(r"[*_~]", "", value).strip().lower()
    value = re.sub(r"[^\w\- ]", "", value, flags=re.UNICODE)
    return re.sub(r"\s+", "-", value)


def markdown_link_errors(path: Path, content: str) -> list[str]:
    errors: list[str] = []
    headings: set[str] = set()
    for line in content.splitlines():
        match = HEADING_RE.match(line)
        if match:
            base = slug(match.group(1))
            heading = base
            number = 1
            while heading in headings:
                number += 1
                heading = f"{base}-{number}"
            headings.add(heading)

    for line_number, line in enumerate(content.splitlines(), 1):
        for match in LINK_RE.finditer(line):
            target = (match.group(1) or match.group(2) or "").strip()
            if not target or target.startswith(("https://", "http://", "mailto:", "tel:", "data:")):
                continue
            target_path, separator, anchor = target.partition("#")
            target_path = unquote(target_path.split("?", 1)[0])
            if not target_path:
                if separator and anchor and anchor not in headings:
                    errors.append(f"{path.relative_to(ROOT)}:{line_number}: missing anchor #{anchor}")
                continue
            resolved = (path.parent / target_path).resolve()
            try:
                resolved.relative_to(ROOT)
            except ValueError:
                errors.append(f"{path.relative_to(ROOT)}:{line_number}: link escapes repository: {target}")
                continue
            if not resolved.exists():
                errors.append(f"{path.relative_to(ROOT)}:{line_number}: missing local link: {target}")
                continue
            if separator and anchor and resolved.suffix.lower() == ".md":
                try:
                    target_text = resolved.read_text(encoding="utf-8")
                except (OSError, UnicodeError):
                    continue
                target_headings = {
                    slug(found.group(1))
                    for found in (HEADING_RE.match(item) for item in target_text.splitlines())
                    if found
                }
                if anchor not in target_headings:
                    errors.append(f"{path.relative_to(ROOT)}:{line_number}: missing anchor in {target_path}: #{anchor}")
    return errors


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--strict", action="store_true", help="Reserved for future stack-specific checks.")
    parser.parse_args()

    errors: list[str] = []
    for required in REQUIRED_FILES:
        if not (ROOT / required).is_file():
            errors.append(f"{required}: required file is missing")

    for path in text_files():
        relative = path.relative_to(ROOT)
        try:
            content = path.read_text(encoding="utf-8")
        except (OSError, UnicodeError) as error:
            errors.append(f"{relative}: cannot read UTF-8 text: {error}")
            continue

        for line_number, line in enumerate(content.splitlines(), 1):
            if line.rstrip(" \t") != line:
                errors.append(f"{relative}:{line_number}: trailing whitespace")
            if any(marker.match(line) for marker in CONFLICT_MARKERS):
                errors.append(f"{relative}:{line_number}: possible merge-conflict marker")
        if content and not content.endswith("\n"):
            errors.append(f"{relative}: missing final newline")
        if path.suffix.lower() == ".md":
            errors.extend(markdown_link_errors(path, content))

    if errors:
        print(f"Repository checks failed: {len(errors)} issue(s)")
        for error in errors:
            print(f"::error::{error}")
        return 1

    print("Repository checks passed.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
