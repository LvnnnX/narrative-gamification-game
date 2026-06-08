# APBN MVP Release Guide

## Scope

MVP includes 12 playable chapters based on `01-projects/riset-opsi-apbn/story-apbn.md`.

Story flow:

1. Surat terakhir ayah
2. Tiba di desa
3. Kamar ayah
4. Ayu datang membantu
5. Canang pertama
6. Ke pasar desa
7. Kegiatan banjar
8. Cerita tentang ibu
9. Salah paham
10. Agus mulai mengerti
11. Bicara dengan Nenek
12. Restu

Core loop:

`dialog → contextual task → vocab puzzle → reward → progress save → menu`

## Data

Chapter data lives in:

`Assets/APBN/Data/chapter_01.json` ... `chapter_12.json`

Fields:

- `chapterId`
- `title`
- `location`
- `puzzleType`: `drag`, `choice`, `order`, `match`
- `vocab`
- `puzzleItems`
- `introDialog`

Edit JSON for story changes. Rebuild scene after structural changes.

## Scenes

Build using menu:

- `APBN → Build Main Menu Scene`
- `APBN → Build Universal Chapter Scene`
- `APBN → Apply Android Build Settings`

Scenes:

- `Assets/APBN/Scenes/MainMenu.unity`
- `Assets/APBN/Scenes/ChapterRuntime.unity`

## Placeholder asset swap

Replace generated UI boxes later with pixel-art prefabs/sprites.

Recommended folders:

- `Assets/APBN/Art/Characters/`
- `Assets/APBN/Art/Backgrounds/`
- `Assets/APBN/Art/PuzzleItems/`
- `Assets/APBN/Audio/SFX/`
- `Assets/APBN/Audio/VO/`

Keep names stable:

- Agus
- Ayu
- Nenek
- Paman
- Warga
- Pedagang

## Android build

1. Build menu items above.
2. `File → Build Profiles → Android`
3. Turn off App Bundle for APK.
4. Build.

Package:

`com.balinusantara.apbn`

Orientation:

Portrait

Min SDK:

API 25
