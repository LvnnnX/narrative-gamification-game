# APBN Prototype — Chapter 2: Tiba di Desa

## Goal

Make 1 playable Android 2D chapter proving core loop.

## Core loop

1. Dialog intro: Agus arrives at Nenek's house.
2. Nenek gives task: place items/areas in house map.
3. Ayu explains key vocab: `kiwa`, `tengen`, `paon`, `lawang`, `natah`, `kamar`.
4. Player drags objects to matching slots.
5. Wrong drop returns item; no fail state.
6. Correct completion unlocks vocab reward + reflection.

## Scene layout

- Canvas portrait `1080x1920`
- Top: background placeholder
- Middle: character placeholders
- Bottom: dialog box
- Puzzle mode: board + slots + draggable item tray

## Puzzle items

| Item | Meaning |
|---|---|
| merajan | family shrine area |
| bale | pavilion |
| kamar | room |
| paon | kitchen |
| natah | yard |
| lawang | door |

## Tone

Gentle. Cultural respect. Learning through context, not punishment.

## Next milestone

Open Unity → create UI scene → wire scripts → test in Play Mode.
