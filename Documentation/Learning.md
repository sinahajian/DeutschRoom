# DeutschRoom development guide

Player instructions: [GDD](GDD.md). Current stage sequence: [GameStages](GameStages.md).

Startup is the first build scene; it asynchronously loads SampleScene. Opening SampleScene directly in the Editor bypasses startup. Keep both scenes in that order and keep the native Unity splash disabled.

The only live course is Assets/Resources/Lessons/IntroA11.json: 428 tasks, 53 portable objects and 79 fixed targets. The spoon stays first; CUR-102 and CUR-191 are retired identifiers. The final live task is CUR-430 at display number 428. The stable PlayerPrefs key DeutschRoom.Learning.IntroA11.v1 stores completed task IDs and object poses; the A1.1 name is retained for save compatibility.

Curated furniture, toilet animation and water effects live in Assets/Art/ImportedHome. ImportedHomeBuilder reapplies them to stable learning roots. Bathroom, bedroom and living-room builders retain those replacements. Documentation/ImportedHomeContent.json lists the selected assets. Keep interaction components on their action owners; VocabularyPart only identifies a part.

Voice recordings are offline in Assets/Resources/VoiceIntroA11. Documentation/IntroVoice.json is the active hashed-phrase manifest, and VoiceIntroA11Index.txt supports metadata-only availability checks. Run python3 Tools/Voice/sync_active.py to check reachability; --apply removes unreachable recordings and updates the manifest/index/profile. Add new actual runtime phrases to the manifest before running Tools/Voice/generate.py. Its --audit-only mode is offline and fails on missing/invalid recordings.

Run the checks described in Tools/Lessons/README.md, Tools/Performance/README.txt, Tools/Optimization/README.txt and Tools/Characters/README.md. Unity interaction checks cover the real course, furnishings, pickup/placement and selected device animations; use an isolated project and separate profile. These checks do not certify phone rendering, audio output, RAM or FPS. Device testing and installation remain separate.

After changing player-facing behavior, update RoomExperience.cs's English guide, equivalent GDD presentation text and relevant GameStages instructions. Regenerate every canonical GDD format with python3 Tools/Documentation/generate_gdd.py and check freshness with --check. Preserve archived requirement IDs in GDD-Technical-2026-11-30.md.
