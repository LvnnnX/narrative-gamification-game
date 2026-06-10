# UI Audit Notes — Narrative Game Restyle

Source note read: `/mnt/c/Users/pande/OneDrive/Documents/Obsidian Vault/01-projects/riset-opsi-apbn/Struktur Tim Game.md`.

Design direction applied:
- UI should feel like part of the story world, not a generic web form.
- Dialog box, choices, Love Meter, transitions, and display typography are game-UI responsibilities.
- Prototype priority: playable node flow first, then polish.

## Findings fixed

1. Branch choice flow skipped the first normal dialog line after showing the correction text.
   - Root cause: `OnBranchChoice()` set `dialogIndex = 0`, then the next tap incremented to 1 before showing dialog.
   - Fix: added a `branchCorrectionPending` handoff so the next tap shows introDialog[0] without a fragile negative index sentinel.

2. Runtime chapter loader had no explicit guard for missing/null chapter JSON assets.
   - Fix: added defensive null/error handling before parsing/loading.

3. Legacy Chapter 02 scene builder referenced a deleted JSON asset.
   - Fix: `APBNSceneBuilder` now references `Assets/APBN/Data/chapter_02.json`.

## Visual restyle

- Warm SNES/Balinese palette direction.
- Canang-gold accents.
- Dark carved-wood dialog shell + cream text panel direction.
- Framed HUD / Love Meter direction.
- Warmer puzzle surfaces + localized hint text direction.

## Verification performed

- Chapter JSON files: 13, IDs `[0..12]`.
- JSON validation issues: 0.
- C# files checked: 42.
- Brace issues: 0.
- `chapter_02.json` exists.
- `git diff --check` clean.
- Static secret/danger scan clean.

## Not run

Unity Editor build/playtest was not run in WSL because Unity CLI is not installed.
Next manual test: open Unity 6000.4.10f1 → run `APBN/Build Universal Chapter Scene` → play Chapter 0/1 branch flow + Love Meter + puzzle completion visually.
