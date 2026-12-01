DeutschRoom — GDD source package

The latest deliverables are always directly in Documentation:

  GDD.md                         Trilingual Markdown for Git and review
  GDD-fa.html / GDD-fa.pdf        Persian colour document / ready-to-share PDF
  GDD-en.html / GDD-en.pdf        English colour document / ready-to-share PDF
  GDD-de.html / GDD-de.pdf        German colour document / ready-to-share PDF

Stable filenames are refreshed in place; dates do not create competing editions.
Each HTML embeds its fonts, icon and images and can be opened independently.
The PDF editions include the same content, images, navigation and page numbers.
The former Presentation/DeutschRoom-GDD-* paths are compatibility symlinks.

To update every format:
  1. Edit equivalent text in Presentation/content.json in all three languages.
  2. Run: python3 Tools/Documentation/generate_gdd.py
  3. Run: python3 Tools/Documentation/generate_gdd.py --check

A normal build renders PDFs as well as HTML and Markdown. It validates page
layout and records source/output hashes in Presentation/build-manifest.json.
A failed export is an incomplete update; --check rejects stale deliverables.
PDF rendering requires local Chrome/Chromium. GDD_BROWSER may specify its path.

Design facts:
  Task counts and display ranges are checked against IntroA11.json.
  Real environment images come from Documentation/VisualReview.
  The HUD drawing is labelled as a schematic. The generated game icon is used
  in the document identity and assigned to each actual build target; WebGL
  exports receive the matching browser favicon.

Keep GDD and GameStages focused on how to play and actual stages. Update
existing player instructions when controls or progression change; do not append
technical/cosmetic changelogs, test logs or build/icon/splash reports. Preserve
Documentation/GDD-Technical-2026-11-30.md as the historical ID registry.
