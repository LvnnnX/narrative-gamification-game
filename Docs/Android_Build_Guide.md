# APBN Android Build Guide

## One-time setup

1. Unity Hub → Installs → Unity 6000.4.10f1 → Add modules:
   - Android Build Support
   - Android SDK & NDK Tools
   - OpenJDK

2. Open project.

3. Unity menu:
   - `APBN → Build Chapter 02 Prototype Scene`
   - `APBN → Apply Android Build Settings`

## Build APK

1. `File → Build Profiles`
2. Platform: `Android`
3. Build type: APK first, not AAB
4. Scene list should include:
   - `Assets/APBN/Scenes/Chapter02.unity`
5. Click `Build`
6. Output folder suggestion:
   - `Builds/Android/APBN_Chapter02.apk`

## Expected player settings

- Product: Adventure Paradise of Bali Nusantara
- Package: `com.balinusantara.apbn`
- Orientation: Portrait
- Min SDK: Android 6.0 API 23

## If input breaks on phone

Use Input System UI module. Current scene builder already creates `InputSystemUIInputModule`.

## If TMP error returns

Delete:

`Assets/TextMesh Pro/Examples & Extras`

Keep:

`Assets/TextMesh Pro/Resources`
