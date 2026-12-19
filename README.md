# Human Evolution — 2D Adventure

A 2D platform adventure built with Unity 2022.1.24f1.

## Current campaign update
- Preserves the original player artwork, forest scene, 16-apple objective and 15-second timer.
- Adds a five-stage campaign progression (Forest, Mystic Cavern, Cloudpeak Mountain, Ancient Temple, Final Realm).
- Adds runtime-generated moving platforms to later stages.
- Adds on-screen left, right and jump controls on touch-capable devices.
- Improves 2D music playback configuration and restores time scale on scene transitions.
- Saves the next unlocked stage using Unity PlayerPrefs.

## Controls
- Desktop: Arrow keys / A-D to move, Space to jump.
- Touch devices: Left, Right and Jump buttons appear automatically.

## Important testing note
The repository changes are source-level implementation only. Open the project in Unity 2022.1.24f1, allow scripts to compile, then test in Play Mode before producing Android/iOS/Windows builds. iOS builds require macOS and Xcode. Android builds require Unity Android Build Support and SDK/NDK/OpenJDK modules.

## Campaign note
The existing Level1 scene is reused for the five-stage progression so the original scene and art are retained. Later stages add progressively more moving platforms and distinct camera-sky palettes at runtime. This is a first playable campaign pass; each stage still needs visual level dressing and playtesting in the Unity Editor.
