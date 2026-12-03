"""Derive voice reachability from the shipped course, scene names and runtime code.
No historical documentation, old stage counts or editor-only test phrases are roots.
"""
import json
from pathlib import Path
import re
from check_object_coverage import object_names

ROOT = Path(__file__).resolve().parents[2]


def strings_in(value):
    if isinstance(value, str):
        yield value
    elif isinstance(value, dict):
        for item in value.values():
            yield from strings_in(item)
    elif isinstance(value, list):
        for item in value:
            yield from strings_in(item)


def active_phrases():
    phrases = set()
    for path in (ROOT / 'Assets/Resources/Lessons').glob('*.json'):
        phrases.update(strings_in(json.loads(path.read_text())))
    # Keep authored literal feedback/help as well as narrated JSON fields. This is
    # deliberately conservative: UI-only literals do not gain recordings here.
    for path in (ROOT / 'Assets/scripts').glob('*.cs'):
        for literal in re.findall(r'"(?:[^"\\]|\\.)*"', path.read_text()):
            try:
                phrases.add(json.loads(literal))
            except ValueError:
                pass
    phrases.update(object_names())
    count = len(json.loads((ROOT / 'Assets/Resources/Lessons/IntroA11.json').read_text())['tasks'])
    # The only synthesized narration string in the current runtime.
    phrases.add(f'Geschafft! Du hast alle {count} Aufgaben geschafft. Du kannst jetzt frei weiterüben.')
    return phrases
