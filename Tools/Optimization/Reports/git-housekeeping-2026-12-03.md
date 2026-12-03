# Git housekeeping — 2026-12-03

The local .git directory measured approximately 3.4 GiB before housekeeping. It now contains one 865.64 MiB object pack (about 866 MiB including metadata). This is repository storage, not Unity build size.

- Library, Temp, Logs, Builds and UserSettings were already ignored. They were not tracked live.
- Added Finder/AppleDouble metadata, IPA/Xcode archives/dSYM products and nested Tools bin/obj ignores. Hand-authored Tools project files remain eligible for tracking; three useful test projects had previously been hidden by the broad csproj rule.
- Untracked only the root .DS_Store; the working file remains. No other pre-existing index entry changed.
- Finder metadata inside .git/refs caused invalid-ref errors. Removed Finder metadata from Git internals and verified connectivity.
- Removed two abandoned temporary object/pack files (585,179,136 bytes total) after checking that no Git process held them open.
- Compacted objects with pruning disabled and reflog expiration disabled. Branches, tags and reflogs were preserved; no history rewrite or commit was performed.
- Moved Git's unreachable cruft pack (1,931,618,229 bytes including indexes) to /tmp/DeutschRoom-git-recovery-2026-12-03. The folder has restore instructions. This move reduced the active repository, not total disk usage by that amount. No required commit, staged object or reflog depends on the external files; the move was automatically reversible if checks failed.

Validation: git fsck --connectivity-only --no-dangling passed before and after the move; refs and index snapshots matched. Relative to the initial index, the only intentional removal was .DS_Store. git count-objects reports zero loose objects and zero garbage. Existing asset/history files remain available. Further removal of committed historical assets would require a separate history rewrite; no such rewrite was done.
