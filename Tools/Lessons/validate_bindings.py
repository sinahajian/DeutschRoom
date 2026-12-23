"""Check runtime scene bindings and data-driven scenario rules without launching Unity.

- Every name/path in Assets/scripts/SceneBindings.cs exists in SampleScene.unity.
- Runtime scripts look up scene objects only through SceneBindings (no scattered
  GameObject.Find literals) and contain no task-ID special cases ("CUR-...").
- Scenario data fields that replaced those special cases reference valid items.
"""
import json
import pathlib
import re

root = pathlib.Path(__file__).resolve().parents[2]
scene = (root / 'Assets/Scenes/SampleScene.unity').read_text()
blocks = re.split(r'^--- !u!', scene, flags=re.M)[1:]
names, go_of, parent = {}, {}, {}
for b in blocks:
    head = b.split('\n', 1)[0]
    if 'stripped' in head:
        continue
    if head.startswith('1 &'):
        names[re.match(r'1 &(\d+)', b)[1]] = re.search(r'  m_Name: (.*)', b)[1].strip()
    elif head.startswith('4 &') or head.startswith('224 &'):
        tid = re.match(r'\d+ &(\d+)', b)[1]
        go_of[tid] = re.search(r'm_GameObject: \{fileID: (\d+)\}', b)[1]
        parent[tid] = re.search(r'm_Father: \{fileID: (\d+)\}', b)[1]
name_of = {t: names.get(g, '') for t, g in go_of.items()}

def exists(path):
    parts = path.split('/')
    for t, n in name_of.items():
        if n != parts[-1]:
            continue
        at, ok = t, True
        for want in reversed(parts[:-1]):
            at = parent.get(at, '0')
            if name_of.get(at) != want:
                ok = False
                break
        if ok:
            return True
    return False

source = (root / 'Assets/scripts/SceneBindings.cs').read_text()
constants = dict(re.findall(r'public const string (\w+) = "([^"]*)";', source))
jars = re.findall(r'"([^"]+)"', re.search(r'PantryJars = \{([^}]*)\}', source)[1])
not_objects = {'FloorSuffix', 'LampBase'}
missing = [f'{k}={v}' for k, v in constants.items() if k not in not_objects and not exists(v)]
missing += [j for j in jars if not exists(j)]
for lamp in ('NightLamp', 'DeskLamp'):
    if not exists(constants[lamp] + '/' + constants['LampBase']):
        missing.append(constants[lamp] + '/' + constants['LampBase'])
assert any(n.endswith(constants['FloorSuffix']) for n in names.values()), 'No room floors found'
assert not missing, f'Scene bindings missing from SampleScene: {missing}'

for path in sorted((root / 'Assets/scripts').glob('*.cs')):
    text = path.read_text()
    if path.name != 'SceneBindings.cs':
        assert not re.search(r'GameObject\.Find\(\s*"', text), f'{path.name}: use SceneBindings for scene lookups'
    assert not re.search(r'"CUR-\d+"', text), f'{path.name}: task-ID special case; use lesson data fields'

lessons = json.loads((root / 'Assets/Resources/Lessons/IntroA11.json').read_text())
data_rules = 0
for task in lessons['tasks']:
    items = {i['name'] for i in task.get('scenarioItems') or []}
    if task.get('requiredHeld'):
        assert task['requiredHeld'] in items, (task['id'], 'requiredHeld must be a scenario item')
        data_rules += 1
    if 'tableRow' in task:
        assert task['tableRow'] in ('', 'back'), (task['id'], task['tableRow'])
        data_rules += 1
print(f'PASS: {len(constants) - len(not_objects) + len(jars) + 2} scene bindings exist in SampleScene; '
      f'no scattered GameObject.Find literals or task-ID branches; {data_rules} data-driven scenario rules valid.')
