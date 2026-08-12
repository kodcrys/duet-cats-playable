# Duet Cats Playable

A Unity playable-ad prototype inspired by a cat rhythm game. Drag each cat to catch the incoming notes, keep the duet going, and complete the song.

## Playable review

[Open the Luna review build](https://playground.lunalabs.io/preview/485353/669258/2af4ccc458009bf9576ca3285b466776a13831b1e3213eb2cc8156c6d35ab363)

## Highlights

- Two-cat, two-lane rhythm gameplay with touch and mouse input.
- MIDI/JSON chart-driven note spawning and an included BabyMonster preview track.
- Normal and strong notes, score feedback, miss handling, and win/lose transitions.
- Portrait and landscape layouts.
- Bundled Spine runtime assets for the cat animations.

## Open the project

### Requirements

- **Unity 6.0.0.62f1**
- **Luna Playable SDK 7.2.0** — the manifest references this as a local package at `../../7.2.0/scripts`.

> If the Luna SDK is not installed at that relative path, Unity will report a missing package. Install the matching SDK or update `Packages/manifest.json` to its local location before opening the project.

### Steps

1. Clone the repository.
2. Open it with Unity `6000.0.62f1`.
3. Allow Unity to resolve packages and import assets.
4. Open [`Assets/Scenes/DuetCatsPlayable.unity`](Assets/Scenes/DuetCatsPlayable.unity).
5. Press Play.

## How to play

1. Choose the song.
2. Drag the white and brown cats along their lanes.
3. Place each cat under the notes as they arrive to catch them.
4. Avoid misses and finish the song to reach the win state.

## Project structure

| Path | Purpose |
| --- | --- |
| `Assets/Scenes/DuetCatsPlayable.unity` | Main playable scene |
| `Assets/DuetCatsPlayable/Scripts` | Rhythm loop, chart parsing, layouts, UI, and scoring |
| `Assets/DuetCatsPlayable/Data` | Gameplay, scoring, layout, and song ScriptableObject settings |
| `Assets/DuetCatsPlayable/Audio` | Song chart and preview audio |
| `Assets/DuetCatsPlayable/Notes` | Note sprites |
| `Assets/DuetCatsPlayable/Spine` | Cat character data and materials |
| `Assets/DuetCatsPlayable/UI` | UI art and sprite glyphs |

## Main configuration

Most gameplay tuning is data-driven through the assets in `Assets/DuetCatsPlayable/Data`:

- `DuetCatsGameplay.asset` — timing, drag tutorial, transitions, and cat catch radius.
- `DuetCatsScoring.asset` — note values and feedback text.
- `DuetCatsLayout.asset` / `DuetCatsLandscapeLayout.asset` — orientation-specific layout values.
- `BabyMonsterSong.asset` — chart and audio references.

## Included packages

- Unity Input System
- Unity UGUI
- Unity Playworks / Luna Playable SDK
- Spine Unity Runtime `4.1.43`

## Version control

The repository includes Unity-focused `.gitignore` and `.gitattributes` files. Generated folders such as `Library`, `Temp`, `Logs`, and IDE project files are intentionally excluded.
