# Tappy Plane

Tappy Plane is a 2D side-scrolling arcade game built in Unity. Keep the red plane airborne by tapping, steer between randomly positioned rock obstacles, collect stars, and score points by passing through each score zone.

## Requirements

- Unity **6000.6.1f1**
- Universal Render Pipeline **17.6.0**
- Unity Input System **1.20.0**
- C# and TextMeshPro

## Opening the Project

1. Clone or download this repository.
2. Open the repository root in Unity Hub.
3. Select Unity `6000.6.1f1`.
4. Open `Assets/Scenes/SampleScene.unity`.
5. Press **Play** in the Unity Editor.

## Controls

| Action | Control |
|---|---|
| Start the game | Tap or left click |
| Lift the plane | Tap or left click |
| Restart | Select **Play Again** after game over |

The plane starts with gravity disabled. The first tap starts the run and enables gravity; later taps apply upward force.

## Gameplay and Features

- Randomly spawned rock hazards
- Scrolling background and ground
- **+10 points** for every score zone passed
- Collectible stars with a collection sound
- Tap, crash, and star sounds plus background music
- Final score and game-over screen
- Scene restart through the **Play Again** button

## Project Architecture

The main implementation is in `Assets/Scripts`:

- `Game Manager.cs` - starts and stops runs, spawns obstacles, tracks score, and restarts the scene.
- `playerController.cs` - handles tap input, plane movement, collisions, triggers, and game audio.
- `Repeating Background.cs` - moves scrolling objects left and wraps them around.
- `obstacle.cs` - extends the repeating background behavior and destroys obstacles after they leave the scene.

The complete game is contained in `Assets/Scenes/SampleScene.unity`.

## Testing

The project report documents the following manual test cases as passing:

| Action | Documented result |
|---|---|
| Tap on the start screen | Game starts and the TAP prompt disappears |
| Tap during play | Plane rises |
| Pass a score zone | Score increases by 10 |
| Touch a star | Star disappears and its sound plays |
| Hit a hazard | Crash sound plays and the game-over screen appears |
| Press Play Again | Scene restarts |

These are documented report results; this README does not claim that the tests were rerun outside the Unity Editor.

## Planned Enhancements

- Save and display a high score
- Increase difficulty over time
- Add a start menu and pause button
- Create an Android build

## Credits

- **Art:** [Kenney Tappy Plane asset pack](https://kenney.nl/assets/tappy-plane)
- **Coin sound:** [Mixkit free coin sound effects](https://mixkit.co/free-sound-effects/coin/)
- **Point and game sound effects:** [Pixabay game point sound effects](https://pixabay.com/sound-effects/search/game%20points/)
- **Additional audio:** [ElevenLabs](https://elevenlabs.io/)
- **Tutorial:** [Unity Tutorial Series: Tappy Plane (2025) by Zabbott](https://www.youtube.com/playlist?list=PLWvKL9B7OkS8QnWLc_SyojpROE29qoLcX)

## Team

- Zeeshan Ahmed
- Shehla Ibrar
- Haris Zafar

Created for the Game Development course at Federal Urdu University.
