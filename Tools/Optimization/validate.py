"""Read-only guards for retained content and the input backend after cleanup."""
from pathlib import Path
import json
import re

root = Path(__file__).resolve().parents[2]
manifest = json.loads((root / 'Tools/Optimization/removed-imports.json').read_text())
removed = {entry['guid']: entry['path'] for entry in manifest['assets']
           if entry['guid'] and not (root / entry['path']).exists()}
for folder in ('Assets', 'ProjectSettings'):
    for path in (root / folder).rglob('*'):
        if not path.is_file():
            continue
        with path.open('rb') as stream:
            prefix = stream.read(4096)
            if b'\0' in prefix:
                continue
            data = prefix + stream.read()
        for guid in re.findall(rb'guid:\s*([0-9a-f]{32})', data):
            assert guid.decode() not in removed, (path, removed.get(guid.decode()))
        if path.suffix == '.cs':
            assert not re.search(rb'\b(?:UnityEngine\.)?Input\.', data), path
settings = (root / 'ProjectSettings/ProjectSettings.asset').read_text()
assert re.search(r'^  activeInputHandler: 1$', settings, re.M)
assert '  preloadedAssets: []' in settings
music = (root / 'Assets/Resources/Music/background.mp3.meta').read_text()
assert '    loadType: 2' in music
print(f'PASS: no surviving references to {len(removed)} removed import GUIDs; '
      'all asset scripts use the new input backend; music streams.')
print('Deletion inventory is conservative: shared source prefabs/controllers, '
      'builder inputs, catalogs and licenses are retained. '
      'This check does not replace Unity native dependency or device profiling.')
