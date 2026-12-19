# Human Evolution — 2D Adventure

A five-world 2D platform adventure. This repository now contains both the original Unity project and a standalone browser edition.

## Play in a browser (no Unity installation required)

Open `web-game/index.html` in a browser, or publish the `web-game` folder with GitHub Pages. The browser edition is designed for portrait mobile and tablet screens and includes:
- Five themed worlds with stage unlocking saved in browser storage.
- Touch-only controls designed for phones and tablets (left, right and jump).
- On-screen touch controls for phones and tablets.
- A 16-apple objective, 60-second timer, pause/retry flow and portal goal.
- Original player artwork exported from the Unity PSD, lightweight sound effects, and a toggleable procedural background soundtrack.
- Artwork loaded from the original Unity project where suitable.

### GitHub Pages deployment

A workflow is included at `.github/workflows/pages.yml`. In the repository settings, set **Pages → Build and deployment → Source** to **GitHub Actions**. Then run the workflow (or push a change under `web-game/`). GitHub will publish the browser build and show its URL in the Actions deployment.

## Original Unity project

Built with Unity 2022.1.24f1. The source-level campaign update preserves the 16-apple objective, uses a 60-second timer, adds five-stage progression, stage-specific runtime platforms, double jump, touch controls, procedural background music and saved progression.

The Unity project has not yet been compiled or play-tested in the Unity Editor. Android/iOS/Windows builds are not included. Android builds require Unity Android Build Support and SDK/NDK/OpenJDK; iOS builds require macOS and Xcode.

## Important implementation note

The browser edition is a separate HTML5 Canvas implementation, not an automatic conversion of the Unity scene. It is independently playable and can be tested without installing Unity. The Unity project remains in the repository for future native builds.
