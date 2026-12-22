# The Sanctum of Silence

**Solo project · Unity 2022.3.40f1 · C# · Windows x64 · About 1–2 months**

Jim wakes up in an abandoned hospital. A letter signed by Amy lies beside his bed. He has twenty minutes to piece together what happened and find a way out.

[**Full walkthrough · spoilers**](WALKTHROUGH.md) · [**Gameplay clip (40 seconds, MP4)**](media/Sanctum-Gameplay.mp4?raw=true) · [**Browse the scripts**](Assets/Scripts)

[![Jim turns his flashlight towards the bedside table and opens the letter.](media/preview.gif)](media/Sanctum-Gameplay.mp4?raw=true)

## Designing the hospital

I made this first-person puzzle game in my first semester. I wanted players to feel watched even though there is no enemy chasing them. In a quiet ward, a ticking clock or a whisper can be enough to make you stop and listen.

I put the first letter beside a clock and a photograph. Later, a key hangs from a maintenance note. Both are easy to miss if you only look for doors.

| The first letter | An empty ward |
| --- | --- |
| [![A flashlight reveals a photograph, a clock and a letter.](media/bedside.jpg)](media/bedside.jpg) | [![A lone chair in the flashlight beam.](media/ward.jpg)](media/ward.jpg) |
| **A key in plain sight** | **Reading a clue** |
| [![A small key hangs from a note.](media/key.jpg)](media/key.jpg) | [![Amy's handwritten letter.](media/letter.jpg)](media/letter.jpg) |

## What I programmed

- [Interaction and puzzles](Assets/Scripts/PlayerInteraction.cs) — A ray from the centre of the camera checks what is within reach. The dot turns red when an action is available. The same button picks up a key, operates the keypad, places a valve or opens a note. While reading, another press closes the page without activating anything behind it.
- [Camera controls](Assets/Scripts/Camera%20Behavior.cs) — Mouse movement is measured in pixels. The right stick controls turning speed, so I can tune each device independently.
- [Menus](Assets/Scripts/Pause%20Menu.cs) and [background blur](Assets/Scripts/MenuBlur.cs) — I added a short controls guide at the start and made it accessible from the pause menu. The blurred scene stays visible behind the interface.
- [Countdown](Assets/Scripts/GameTimer.cs) and [escape](Assets/Scripts/GameVictory.cs) — The timer limits exploration. Reaching the exit ends the run and presents the victory screen.

## Controls

Headphones recommended for the gameplay clip.

| Action | Mouse & keyboard | Controller |
| --- | --- | --- |
| Move | W A S D | Left stick |
| Look | Mouse | Right stick |
| Interact / close a note | E | RT / R2 |
| Flashlight | F | LT / L2 |
| Pause | Esc | Menu / Options |

[Main menu](media/menu.jpg) · [In-game controls guide](media/controls.jpg)

## Development notes

The [scripts](Assets/Scripts) and [blur shader](Assets/Resources/SanctumBlur.shader) are excerpts from my project. The full Unity scenes and third-party assets stay private. The interaction code also uses NavKeypad.

The gameplay clip uses scripted camera movements in a separate capture build and a mix of the game's sound effects.

I developed the game solo using third-party art, audio and other resources. Those resources remain subject to their respective licences.
