#!/usr/bin/env python3
"""Remove unreachable recordings and synchronize the active offline voice pack.
Default is read-only. --apply deletes only phrases unreachable from current runtime
and catalog roots; generation remains a separate explicit operation.
"""
import argparse
import json
from pathlib import Path
from active_phrases import ROOT, active_phrases


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    path = ROOT / 'Documentation/IntroVoice.json'
    manifest = json.loads(path.read_text())
    reachable = active_phrases()
    active = {key: text for key, text in manifest.items() if text in reachable}
    destination = ROOT / 'Assets/Resources/VoiceIntroA11'
    unused = [clip for clip in destination.glob('*.wav') if clip.stem not in active]
    missing = [key for key in active if not (destination / (key + '.wav')).is_file()]
    if missing:
        raise SystemExit('Active recordings are missing; refusing cleanup: ' + ', '.join(missing))
    index = ROOT / 'Assets/Resources/VoiceIntroA11Index.txt'
    expected_index = '\n'.join(sorted(active)) + '\n'
    profile_path = ROOT / 'Documentation/IntroVoiceProfile.json'
    profile = json.loads(profile_path.read_text())
    stale = active != manifest or unused or index.read_text() != expected_index or profile['clips'] != len(active)
    size = sum(clip.stat().st_size for clip in unused)
    if args.apply:
        for clip in unused:
            clip.unlink()
            Path(str(clip) + '.meta').unlink(missing_ok=True)
        path.write_text(json.dumps(active, ensure_ascii=False, indent=2) + '\n')
        index.write_text(expected_index)
        profile['clips'] = len(active)
        profile_path.write_text(json.dumps(profile, ensure_ascii=False, indent=2) + '\n')
    print(f'{len(active)} active phrases; {len(unused)} unreachable recordings '
          f'({size / 1024**2:.2f} MiB) {"removed" if args.apply else "found"}.')
    if stale and not args.apply:
        raise SystemExit(1)


if __name__ == '__main__':
    main()
