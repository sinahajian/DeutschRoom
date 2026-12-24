# Mobile output inspection

**Historical measurement:** these reports used mobile narration quality 0.55. The current configuration (user decision, 2026-12-23) is narration at Vorbis 0.6, sound effects at 0.3 (footsteps 0.25) and background music at 0.5. Current build size has not been remeasured; the numbers below describe the earlier build, not the current configuration.

Measured on 2026-12-03 in an isolated copy using Unity 6000.6.7f1. Sizes below are MiB (1,048,576 bytes).

| Artifact | Before | After |
| --- | ---: | ---: |
| Android ARM64 release APK | 98.95 | 66.43 |
| iPhone ARM64 release IPA, unsigned | not measured | 71.52 |
| iPhone unsigned app before ZIP compression | not measured | 143.99 |

Android APK reduction: 32.87%. The baseline already contained the new shared sink audio. Both APKs used the same target, IL2CPP, GLES3 and LZ4HC settings. Only the mobile asset settings, compact personal-print imports, small code fixes and stale null material references differ. The app/product identity in these inspection builds is isolated from the user's saved profile. These are inspection artifacts, not store submissions.

The iOS Xcode export was compiled with the installed iPhoneOS SDK, Release/ARM64, signing disabled and no dSYM output. The unsigned IPA is an actual ZIP of that built app, not an estimate from project folder size. Store signing, encryption and device thinning can change the final distribution/download size. Unity report `bytes` includes auxiliary build outputs; use `packageBytes` for APK size and `ios-device-build.json` for the iOS app/package.

Android and iOS packed-asset reports contain all 1035 active narration recordings and no assets in the removed-import inventory. Scene validation confirms 53 portable targets, 79 fixed targets and 428 tasks. No furniture, objectives or save identifiers were removed. All narration remains reachable; mobile Vorbis quality is 0.55 at the original 24 kHz. Thirty-eight reachable texture importers have bounded mobile sizes and Android ETC2 / iOS ASTC settings. Power-of-two personal-print imports preserve the source photograph's display aspect ratio.

The supplied 3,038,583-byte tap recording became a 9.75-second crossfaded mono 24 kHz loop of about 58 KiB. Both sinks share it; closing a tap stops it, game pause pauses it, and its sound is positional. The source MP3 in Downloads remains intact. Four unused vendor guide/support files and two dangling material texture references were removed. License/provenance files remain. The previously quarantined delete folder and old cleanup archive were deleted.

Verification: Android build succeeded; iOS export and Xcode build succeeded; full native interaction/curriculum regression passed after the final texture fix, including shared sink audio wiring, fill/drain, pause, fixtures, narration and save continuation. Documentation, localization, startup, character, voice reachability/coverage, asset validation and narrator cache checks passed. GDD HTML/PDF editions are current. Physical-device RAM/FPS and listening tests have not been measured.

Full inventories: [Android before](android-before.json), [Android after](android-after.json), [iOS packed export](ios-export.json), [iOS device build](ios-device-build.json), [summary](summary.json).
