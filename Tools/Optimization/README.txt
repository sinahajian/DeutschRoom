Project cleanup and runtime allocation checks

python3 Tools/Optimization/validate.py
python3 Tools/Characters/validate.py
python3 Tools/Startup/validate.py
python3 Tools/Lessons/validate_assets.py

removed-imports.json records deleted imported assets. Unity's native
AssetDatabase.GetDependencies was run against the live scenes, Resources,
rendering/settings, curated models and required rebuild inputs in an isolated
copy. Runtime path loads and source-builder inputs are explicit roots. Unused
vendor galleries, alternate models, shaders, textures and redundant guides are
removed; license/provenance text remains. Source-byte savings are not APK or measured RAM savings.

Voice reachability comes from the current runtime, catalog, case pages and live
vocabulary. Tools/Voice/sync_active.py checks/prunes unreachable recordings and
updates the voice manifest, availability index and profile. Old numbered-stage
announcements and unused success narration are not runtime roots. Audio metadata
uses AudioImporter v8 and keeps existing GUIDs and recording quality.

GameInput replaces legacy keyboard/mouse/touch polling. EnhancedTouch is enabled
before scene loading and resets its owned registration when entering play again.
Mouse displacement keeps the old 0.1 scale; movement retains 3-unit/s axis
smoothing and reversal snap. The unused preloaded default action asset is gone.
No player-facing controls, tasks or save IDs change.

Background music now streams. Headroom and map-help obstruction queries reuse
32-hit buffers and fall back to complete allocating queries on overflow, keeping
collision/door detection correct in dense geometry.

Follow up in Unity/Profiler on the same device: startup, simultaneous touch
movement/look, posture under a ceiling, double-tap/drag/cancel/UI isolation,
Alt-pointer use, menu/case scrolling, map target/door help, and music
mute/resume/voice ducking. Compare allocation rate and native Audio memory.
Library is generated Editor cache and was not deleted from the open project.

Native input regression (Unity 6000.6.7f1):
Create a separate empty Unity project outside the working repository. Copy
Assets/scripts/GameInput.cs to its Assets folder and InputSmoke.cs from this
folder to its Assets/Editor folder. Install the same Input System package and
create an empty .input-smoke-project file at that isolated project's root.
Run Unity -batchmode -nographics -projectPath <isolated-project>
-executeMethod InputSmoke.Run -logFile <external-log>.
The marker guard prevents running against this working project. The harness
uses the package's internal test update override only in that isolated process;
production GameInput uses ordinary runtime updates. It checks keyboard/modifier/
answer keys, mouse position/delta/buttons, absent devices, simultaneous contacts,
stable IDs, touch move/end/cancel and idempotent touch-support ownership cleanup.
These synthetic native device checks do not certify rendered UI or phone input.

Mobile output inspection:
Assets/Editor/MobileAssetOptimization.cs applies Android ETC2 / iOS ASTC 6x6
texture overrides (1024px colour, 512px normals/small milk maps). Speech audio
is excluded: lesson/object recordings retain their original quality 1 defaults. Source recordings,
GUIDs, existing load/cache behavior, game tasks and desktop voice quality remain.
Personal print imports use power-of-two sizes for hardware compression; the
picture geometry uses source dimensions to preserve the photograph's aspect.
New voice metadata from generate.py preserves original speech defaults.

MobileBuildAudit.cs belongs in Assets/Editor only in a disposable marked project.
Run Android or IOS via -executeMethod after switching the corresponding target.
It produces actual packed-asset and output-file reports. packageBytes is the APK
file size; bytes is Unity's total build-output accounting, including auxiliary
files, and must not be presented as installed app size. An iOS Xcode export is
not a signed IPA. Reports/ contains the measured comparison and asset lists.
The ordinary Android test APK builder also uses LZ4HC compression.
