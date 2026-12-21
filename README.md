# Unity 2D Adventure

A small 2D platformer built with **Unity** and **C#**. The player runs and jumps through a level, collects apples against a countdown timer, and has to reach the goal to win.

## Gameplay

- Move left and right, jump, and flip the character to face the direction of movement.
- Collect all **16 apples** and reach the **Goal** before the **15-second** timer runs out.
- Win and lose panels with restart and back-to-menu buttons.
- Pause / resume button during play.
- Start menu with Play and Quit buttons.
- Scrolling sky background.

### Controls

| Action | Keys |
| --- | --- |
| Move | Arrow keys or `A` / `D` |
| Jump | `Space` |

## Project status

| Scene | State |
| --- | --- |
| `StartScene` | Start menu (Play / Quit) |
| `Level1` | Complete and playable |
| `Level2` | Placeholder scene, not built yet |

## Scripts

All gameplay scripts are in `Assets/Level1/`.

| Script | Responsibility |
| --- | --- |
| `PlayerController` | Horizontal movement, jump, sprite flip, apple and goal trigger handling |
| `GameManager` | Countdown timer, apple counter, win/lose rules, pause, restart, next level loading |
| `Goal` | Alternative goal trigger (currently the goal is detected in `PlayerController`) |
| `Apple` | Alternative apple pickup trigger (currently handled in `PlayerController`) |
| `StartMenu` | Start and quit actions for the main menu |
| `SceneManagement` | Small helper for loading and restarting scenes |
| `SkyScroller` | Looping horizontal sky scroll |
| `backgroundMusic` | `MusicManager` class that plays a music clip through an `AudioSource` (not attached in the scenes yet) |

## Run the project

1. Install **Unity Hub** and Unity **2022.1.24f1** (a newer 2022 LTS also works; Unity will offer to upgrade the project).
2. Clone the repository:
   ```bash
   git clone https://github.com/Shiva1368/unity-2d-adventure.git
   ```
3. In Unity Hub choose **Add project from disk** and select the cloned folder.
4. Open `Assets/StartScene.unity` and press **Play**.

## Built with

- Unity 2022.1 (2D, Physics2D)
- C#
- TextMesh Pro for UI text

## Roadmap

- Build out `Level2`.
- Replace the vertical-velocity jump check with a proper ground check.
- Publish a playable WebGL build.
