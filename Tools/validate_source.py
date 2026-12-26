#!/usr/bin/env python3
"""Lightweight source sanity checks; this is not a Unity/C# compiler."""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
CS_FILES = sorted((ROOT / "Assets" / "ONFIRE" / "Scripts").rglob("*.cs"))
errors = []

def strip_comments_and_strings(source: str) -> str:
    token = re.compile(r'//[^\\n]*|/\\*[\\s\\S]*?\\*/|@?"(?:""|\\\\.|[^"\\\\])*"|\\x27(?:\\\\.|[^\\x27\\\\])*\\x27')
    return token.sub(lambda m: " " * len(m.group(0)), source)

if not CS_FILES:
    errors.append("No C# scripts found.")

for path in CS_FILES:
    source = path.read_text(encoding="utf-8")
    clean = strip_comments_and_strings(source)
    stack = []
    pairs = {")": "(", "]": "[", "}": "{"}
    for index, char in enumerate(clean):
        if char in "([{":
            stack.append((char, index))
        elif char in ")]}":
            if not stack or stack[-1][0] != pairs[char]:
                errors.append(f"{path.relative_to(ROOT)}: unmatched {char} at offset {index}")
                break
            stack.pop()
    if stack:
        errors.append(f"{path.relative_to(ROOT)}: unclosed {stack[-1][0]}")

    declared = re.findall(r'\\b(?:class|struct|enum|interface)\\s+(\\w+)', clean)
    if path.name.endswith(".cs") and declared and path.stem not in declared:
        # Multiple-type files are allowed; only warn when a MonoBehaviour filename
        # doesn't contain its matching public component type.
        if "MonoBehaviour" in clean and not any(name == path.stem for name in declared):
            errors.append(f"{path.relative_to(ROOT)}: MonoBehaviour file name does not match a declared type")

if not (ROOT / "Assets" / "ONFIRE" / "Art" / "ONFIRE_AppIcon.svg").is_file():
    errors.append("ON FIRE app icon SVG is missing.")

print(f"Checked {len(CS_FILES)} C# source files.")
if errors:
    for error in errors:
        print("FAIL:", error)
    sys.exit(1)
print("PASS: delimiters and required icon asset are present.")
print("NOTE: Unity compilation, scene validation, and Android build require the Unity Editor.")
