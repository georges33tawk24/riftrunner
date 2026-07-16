# Rift Runner Production Campaign Implementation Plan

**Goal:** Expand the verified vertical-slice architecture into a complete first release with five substantial normal stages, one multi-phase boss stage, progression/save/UI, multiple enemy variants, audio/presentation, and Android/iOS publishing automation.

**Architecture:** Deterministic editor builders consume authored stage blueprints and generate scenes with stable IDs. Existing runtime adapters remain shared. New boss, campaign, save, UI and audio adapters wrap the reviewed core models. Every normal blueprint must pass `LevelLayoutValidator` before scene generation; boss blueprints retain universal exit rules. Unity execution remains a publishing-computer gate.

## Task 1: Campaign blueprint and validation layer

- Add six immutable blueprints: Breach Alley, Neon Bazaar, Transit Spine, Flooded Undercity, Rift Foundry, Core Citadel.
- Normal stages: 220–320 route tiles, three checkpoints including start, 4–6 encounters, at least two traversal set pieces, reward branch, hidden fragment branch, reconnect, no shortcut.
- Encode platform runs, pits, walls, hazards, checkpoints, encounter arenas, branches, decorations and camera-center bounds.
- Add offline tests proving all six definitions pass the reviewed validation rules and have estimated first-clear targets of 6–12 minutes.

## Task 2: Deterministic six-scene campaign builder

- Generate one scene per blueprint using 32 PPU market tiles/background layers.
- Place explicit player, camera, HUD, controls, checkpoints, hazards, encounter gates, fragments and exits.
- Build 4–6 arena encounters per normal stage and a dedicated boss arena.
- Rebuilding replaces generated scenes and build-settings entries without duplicates.

## Task 3: Enemy roster and encounter variety

- Import standalone PNG sequences for Alien02–Alien05.
- Add authored enemy profiles for chaser, flyer, ranged attacker, bruiser and ambusher using shared reviewed state logic.
- Add projectile/contact attack variants and arena spawn composition.
- Keep stable target/enemy IDs and deterministic encounter completion.

## Task 4: Three-phase robot boss

- Add `BossController2D` around reviewed `BossPhaseModel` using Character3 robot sequences.
- Phase one: ground pursuit/slam; phase two: projectile volleys and arena hazards; phase three: faster mixed patterns.
- Telegraph every damaging action, cancel permanently on death, unlock Core Citadel exit exactly once.

## Task 5: Campaign progression, upgrades and save adapter

- Wrap reviewed progression/rating/save sanitization APIs in a versioned local JSON save service.
- Sequentially unlock six stages; retain best ratings, fragments, currency, weapon upgrades and hammer unlock.
- Add deterministic daily objective display without network dependency.

## Task 6: Menus, stage select, results and settings

- Build generated main menu, stage select, pause, settings, upgrade and results screens from supplied UI.
- Landscape safe-area layout; minimum 48-point controls; configurable control opacity/position and audio levels.
- Support keyboard and touch without manual hierarchy work.

## Task 7: Audio and presentation polish

- Route music, shot, hit, portal, checkpoint, victory and boss cues through pooled/configured sources.
- Add parallax night market layers, portal transitions, hit flashes, damage feedback and camera impulses.
- Preserve gameplay when optional presentation assets are absent.

## Task 8: Campaign tests and publishing handoff

- Add EditMode validation tests and PlayMode smoke flow for every generated scene.
- Add Android development/AAB and iOS Xcode export automation with landscape orientation and bundle/version settings.
- Publishing computer must pass strict uGUI compile, scene generation, EditMode, PlayMode and platform builds before store-ready claims.
