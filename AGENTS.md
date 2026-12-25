# DeutschRoom project instructions

## Keep the user's design documents current

The user wants GDD and GameStages to describe how to play and the actual stages.
Update existing player instructions when controls or progression change. Do not
append technical changelogs, dated implementation reports, test logs, build/icon/
splash-setting reports or removed-feature lists to these documents. Purely
technical/cosmetic changes do not require new GDD/GameStages text. Preserve
existing historical files and tracking IDs without adding routine change reports.

Before changing game design, content, scenes, controls, UI, audio or progression, read:

- `Documentation/GDD.md` — game description, controls and play flow in Persian, English and German.
- `Documentation/GameStages.md` — the player-facing sequence from stage 0, objectives and completion rules.
- `Documentation/tools.txt` when objects, rooms or architecture are affected.

When a user-requested change affects how to play or the stage sequence, update the affected instructions in the same task:

1. Update the affected GDD requirements in all three languages. Distinguish implemented, requested future work, unverified behavior and current limitations. Do not label a plan as implemented.
2. Update affected stage entries, shared rules, numbering or ending in GameStages.md. Append actual new objectives when implemented; do not invent playable stages for UI/audio-only changes or merely planned content.
3. Preserve existing document tracking IDs and change history. These IDs are documentation identifiers, not a claim that runtime task assets exist.
4. Verify actual progression against `Assets/scripts/LearningProgress.cs`, `PickupItem.LessonOrder` and the pickup GameObject names in `Assets/Scenes/SampleScene.unity`. Preserve the spoon-first swap. Do not assume that documentation section numbers in tools.txt equal gameplay stage numbers.
5. When new objects, room elements or architecture are added, register their German name including article, Persian translation and English translation in tools.txt. Keep internal construction numbers/directions out of player-visible vocabulary.
6. Update the document date using the user's local date when its player-facing content changes. Keep Persian, English and German descriptions equivalent. Describe current play, not the development change; do not fabricate stages or changelog entries.

The three-language requirement applies to these documents. It does not by itself authorize translating the game's UI or altering gameplay to match a draft. For documentation-only work, verify links, counts and consistency; a Unity run is not required.

Bedroom F01–F04, living-room/entrance F05–F08 and bathroom F10/F11 are built. F09, F12/F13 and the first four F14 rows are also built. The final F14 bin bag and F15/F16 are also built; all eighty planned instances are complete. Additional unplanned furniture requires a subsequent request.

## Planned furniture inventory

`Documentation/tools.txt`, section 14, contains room-specific future batches F01–F16. A row starting with `[ ]` means NOT ADDED at that location. Do not spawn these items just because they are listed. When the user requests a batch and an item is actually built and verified, remove only that row's `[ ] ` prefix so it becomes a normal inventory entry. Keep other instances of the same noun in other rooms pending. Update GDD.md and GameStages.md for the implemented change; planned batches alone are not playable stages.

After rebuilding generated kitchen contents, garden or home architecture, reapply Tools > DeutschRoom > Apply Visual Polish if those objects/material assignments were regenerated. Preserve subsequent inventory sections in tools.txt when rebuilding an earlier section.

FixedLearningTarget entries now follow portable pickup targets in LearningProgress. Read both target populations before changing stage numbers or migrating saves. VocabularyPart is identification metadata; do not replace the interaction-owning KitchenInteractable on handles, lids or legs with a label component. Component identification should preserve pickup/open actions and display/speak its owner when available.

After rebuilding home/kitchen architecture, rerun Bathroom & Vocabulary annotation when needed to restore component/whole-object labels on regenerated objects. Preserve the bathroom root and completed F10/F11 inventory status. BathroomFurnishingBuilder generates fixed targets and part metadata; its catalog is Documentation/BathroomContent.json. Use Tools/Voice/generate.py after adding new phrases to Voice.json.

BedroomFurnishingBuilder generates the 20 F01–F04 instances in a separate BedroomFurnishings root; Documentation/BedroomContent.json records fixed orders 10–29, after bathroom orders 0–9. Keep both generated furnishing roots when editing the house. All eighty planned instances are built; none remain pending. Appending fixed targets shifts the article-task display numbers; migrate previous fixed counts without restarting or erasing the user's saved profile.

LivingHallFurnishingBuilder generates F05–F08 in LivingHallFurnishings, fixed orders 30–49; preserve this root alongside bedrooms and bathroom. LivingHallContent.json records its catalog. Current sequence: 53 pickups, 80 fixed targets, three article tasks (136 total). Keep corridor and doorway routes clear when placing further furnishings.

HouseAccessoryBuilder generates HouseAccessories, fixed orders 50–69; preserve it with all other furnishing roots. HouseAccessoryContent.json records F09, F12, F13 and the first four F14 items. Washing machine/basket/detergent are in the bathroom northeast; drying rack/peg in bedroom 2; cleaning tools on the bathroom south wall. All are fixed identification targets, with two washer Openables. All eighty planned instances are now built.

FinalFurnishingBuilder generates FinalFurnishings at orders 70–79, catalog FinalFurnishingContent.json. Preserve all five furnishing roots. RoomLightSwitch is the child action owner for the hallway rocker and toggles three living-room lights; its parent is the fixed learning target. All 80 F01–F16 item rows are built. Device testing is performed by the user; do not install onto their phone as part of furnishing work.


## Keep the player guide current

For every new or changed player-facing feature, update the English How to play guide in Assets/scripts/RoomExperience.cs in the same task. Explain how the player accesses and uses it, with accurate touch and keyboard/mouse instructions where applicable. Also maintain the existing trilingual GDD/GameStages updates. New or changed lesson instructions must include a matching englishInstruction in IntroA11.json; translation help must not complete tasks or reveal answer choices.

## Hall mirror removal — 2026-11-23

Hall_Mirror was explicitly removed by the user. Do not restore it when rebuilding F05–F08. Fixed order 48 remains vacant; all other orders stay unchanged. Earlier eighty-item completion statements describe build history: current population is 53 portable/79 fixed targets. CUR-102 and CUR-191 are retired (historical plan IDs only); current playable sequence has 428 tasks ending in CUR-430 at display number 428. Preserve ID-based saves and the bathroom mirror.


## Canonical GDD deliverables — 2026-11-30

Keep the latest design deliverables directly in Documentation with stable names:
GDD.md (trilingual, readable Git source), GDD-fa.html / GDD-en.html / GDD-de.html,
and GDD-fa.pdf / GDD-en.pdf / GDD-de.pdf. Update equivalent descriptions in
Documentation/Presentation/content.json, then run
`python3 Tools/Documentation/generate_gdd.py` to regenerate ALL formats, including
PDFs. Run the same command with `--check` to verify freshness. Never report a
GDD update complete with stale PDFs. Presentation/DeutschRoom-GDD-* entry points
are compatibility symlinks to the canonical files, not separate editions.
Preserve the original requirement IDs/history in
Documentation/GDD-Technical-2026-11-30.md as an archive; do not append routine
technical reports. Keep presentation prose focused on how to play and stages. Continue updating GameStages.md for relevant changes. The house/DE icon is shared across build targets. Keep its GUID and the
DeutschRoomApplicationIcon pre/post-build callbacks intact: actual target slots
are assigned before each build and WebGL gets its favicon afterwards. The
DeutschRoomIconAssets helper derives adaptive/layered/wide/browser assets without
changing the original. Store listing artwork and separately hosted custom web
pages are managed outside the Unity build. Native platform appearance is not
verified solely by compilation.


## Startup loading — 2026-11-30

Keep Assets/Scenes/Startup.unity first and SampleScene.unity afterwards in build
scene lists. The test APK builder uses both; StartupBuildValidation rejects
custom builds that omit that order. StartupLoadingScreen asynchronously shows
Resources/Branding/DeutschRoom-loading and loads the home directly,
without an artificial timed hold. Under the cover it then renders each room once
in four directions with a temporary camera (frame-count bound, "Wird vorbereitet"),
so shader pipelines and textures are prepared before play instead of stuttering
during the first guide steps. Keep gameplay input/IMGUI hidden until its
cover is gone. Opening SampleScene directly in the Editor intentionally bypasses
startup; use Startup to inspect the actual entry flow. Native/device appearance
is not certified by managed or compile checks alone. Per the updated user request,
keep the native Unity splash and Unity logo disabled; StartupBuildValidation
enforces both settings before builds. Do not restore the Unity splash or add a
wait for SplashScreen.isFinished.


## Object naming and distance hint

Single pointer taps/clicks do not name objects. Two short taps/clicks on the same
resolved nearby owner name it; aiming and ANHÖREN/F remain available. Dragging,
holding, cancellation, UI use and switching objects must not form a name pair.
A fresh outside press dismisses the move-closer feedback without activating
anything behind it. The First steps guide (HandsOnTutorial, 7 controlsPractice
steps: look, move, spoon, name, pickup, rotate, place) teaches double-tap naming in
its name step; keep its texts, translations and validators consistent.


## Scene installation lifecycle

The first scene is Startup, not the home. Runtime installers for existing scene
objects must subscribe to SceneManager.sceneLoaded before initial scene loading,
with unsubscribe-before-subscribe and an idempotent per-object component check.
RuntimeInitializeOnLoadMethod(AfterSceneLoad) alone runs only for initial startup
and misses SampleScene loaded asynchronously. Preserve per-scene mirror and
furnishing installation when changing the entry flow.


## Optional map target help

Map Help is opt-in and resolves the exact current LearningProgress/scenario target.
Keep review hints concealed until requested. Blue proxies have no colliders or
learning/interaction components; original renderers/materials remain authoritative.
Never reveal grammar choices, advance a lesson, identify an object or operate a
device from help. Clear help on TaskChanged and hide overlays in menus, modal UI,
startup and reflection cameras. Protected scenarios must not receive extra door-
opening instructions. Keep map Help/Hide help/Close map and guidance text translated
through SupportLanguages, including the RTL rendering boundary.


## Replacing object models

When replacing an object model, delete its previous scene geometry and colliders;
do not leave the old model hidden or disabled behind the replacement. Preserve
the learning owner, stable IDs, identification anchors and interaction behavior,
and transfer needed part labels and colliders onto the new model.


## Rendering performance setup

Run Tools > DeutschRoom > Apply Performance Setup (batch: PerformanceSetup.Run)
after any builder regenerates architecture, furnishings or pantry visuals, and
after Apply Visual Polish. It regenerates the lighter rice/pasta/coffee jars,
turns off shadows for renderers under 0.25 m, marks only fixed opaque walls,
floors and ceilings as occluder/occludee static and rebakes occlusion culling.
Never mark doors, glass, frames, pickups or other moving objects static, and do
not enable static batching (help proxies and runtime code read original meshes).
Voice clips import as Compressed In Memory (Tools/Voice/generate.py) to avoid a
decode hitch on first playback. Mobile shadows use 15 m and one cascade; PC 20 m.
MobileFramePacing adapts URP renderScale on phones (in memory only), requests a
60 Hz mode on 90/120 Hz Android panels, keeps the screen awake and lightens bloom.
DeviceQualityRules picks a Low/Medium/High phone tier from RAM and CPU cores
(Low: no MSAA/bloom, hard 512 shadows at 10 m, lighter mirror); a phone still slow
at the minimum render scale drops one tier and stores that cap in PlayerPrefs until
the installed build changes (Application.version plus the Android versionCode that CI increments). Desktop/Editor keep the authored settings.
Android stays on OpenGL ES 3 only (Vulkan caused a black screen on one phone).
Mobile_RPAsset has light cookies, lens flares (data-driven and screen-space), terrain
holes and Adaptive Performance off because nothing uses them; re-enable before adding
cookies or flares. HDR and light layers stay on.
The minimap bakes static floors/walls into one texture; the mirror renders only
with line of sight to its glass.
Adjacent kitchen doors hinged on a shared edge open less so they never intersect:
sink right/prep left 70°, wall cabinets 01–03 inner doors 85°. The juice carton
parts are scaled by KitchenContentBuilder.JuiceScale to fit the top fridge shelf.


## Runtime robustness notes

OnDestroy restore logic (poses, activation, practice state) must check
SceneTeardown.InProgress(this) and only release owned assets during scene unload or
quit. Lesson highlight materials come from LessonMarkerMaterial (null-safe fallback).
LearningProgress sets its PlayerPrefs value immediately but batches PlayerPrefs.Save
(3 s, plus pause/quit/disable). Startup loads SampleScene with allowSceneActivation
false while the version check runs; activation waits for the check, so a forced update
still blocks play. Room lights stay realtime because players switch them; mobile tiers
limit per-object lights instead. By user decision (2026-12-23) voice clips import at Vorbis 60% (mono 24 kHz, 2D) and
sound effects such as doors and water (Assets/Audio, Flush.wav) at 30%; footsteps
(FootstepTile.mp3) at 25%.
Background music (streamed) is at 50%. Do not change these levels without asking.


## Code layout

Assets/scripts is the DeutschRoom.Runtime assembly (DeutschRoom.Runtime.asmdef; refs:
Input System, URP Core/Universal runtime, uGUI). Assets/Editor stays in
Assembly-CSharp-Editor and third-party scripts (Clock, Brick Project Studio) stay in
Assembly-CSharp, so runtime code must not reference them. New package dependencies in
Assets/scripts need an asmdef reference. Lesson checks load DeutschRoom.Runtime.dll.
RoomExperience is split into partial files: main (state, lifecycle, styles), Layout
(safe area, UI scale, rects), Pointer (hit testing), Hud (gameplay HUD), UiLayer, Menu, Panels, Guide (How to play/controls reference texts; read by
Tools/Localization/collect_sources.py), HandsOn (First steps card), Language,
MapHelp and Visuals.

Runtime code finds scene objects only through Assets/scripts/SceneBindings.cs (names,
paths, the hall zone). When a builder renames or moves a bound object, update that file
and run `python3 Tools/Lessons/validate_bindings.py`, which checks every binding against
SampleScene and rejects new GameObject.Find literals or "CUR-..." branches in runtime
code. Task-specific scenario behaviour belongs in IntroA11.json fields (requiredHeld,
tableRow; "hall" steps draw the hall zone), not in task-ID checks.

Company name is SinaDanialMehdi (user decision, 2026-12-24); application identifiers stay
com.Sinahm.DeutschRoom. The company name changes desktop/Editor PlayerPrefs and
persistentDataPath locations, not Android/iOS saves.

## Runtime UI (uGUI)

All runtime UI is uGUI built in code (Assets/scripts/UiKit.cs; no prefabs, no
EventSystem: buttons poll GameInput). Do not add OnGUI/GUI calls; GUIStyle is used only
to measure text for SupportTextLayout. RoomExperience.UiLayer.cs hosts a canvas (sorting
90, below MobileControlsUI 100) in UI units: top-left origin, safe area, scaleFactor =
UIScale. The layout Rects drive both drawing and TryPointer hit testing. Fixed layer
order: HUD < map < panels < menu < First steps < How to play < language screens; HUD and
map have nested canvases because they move while walking. Partials: Hud, MapHelp (map,
help controls, banner), Panels (notice, feedback, case, answers), Menu, HandsOn, Guide,
Language. Layouts are synced in LateUpdate every frame, so never write unchanged values
that dirty a canvas: use PlaceUi/PlaceFill/PlaceLine and pass size/alignment to
StyleSupportText instead of overwriting them. Do not use a URP overlay UI camera: it
renders at the reduced mobile renderScale and triggers mirror/map-help camera callbacks.
After changing SupportLanguage or SupportTextLayout also run
`dotnet run --project Tools/Localization/Checks` from the repository root.
