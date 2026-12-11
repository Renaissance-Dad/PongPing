# PongPing

*Yet another Unity school assignment.*

**Two paddles. One ball. A suspicious amount of pink.**

![PongPing Banner](Docs/pongping_banner.png)

PongPing is a small Pong-inspired arcade game built with **Unity 6 and
C#** as part of my programming studies at Thomas More.

Inspired by the original arcade classic, it brings the timeless battle
of paddle versus paddle to a decidedly pink playing field.

No sprawling open world. No crafting system. No loot boxes. Just you,
your opponent, and a little white ball.

## Features

-   Classic Pong-inspired gameplay
-   Minimalist visuals with a bright pink playing field
-   Simple keyboard controls
-   Custom ball movement and collision handling
-   Capped ball speed to reduce collision tunneling
-   No Rigidbodies nonsense.
-   Built with Unity 6 and C#

![PongPing Screenshot](Docs/pongping_screenshot.png)

## Getting Started

### Play the game

Download the latest Windows build from:

**[PongPing on itch.io](https://renaissance-dad.itch.io/pongping)**

1.  Download the Windows ZIP archive.
2.  Extract the archive.
3.  Run `PongPing.exe`.
4.  Enjoy!

No installer required.

### Build from source

Requirements:

-   Unity 6
-   Unity Hub
-   Git

Steps:

1.  Clone this repository.
2.  Open Unity Hub.
3.  Select **Add project from disk**.
4.  Select the cloned PongPing folder.
5.  Open the project with Unity 6.
6.  Open the main Pong scene.
7.  Run the project using the Unity Editor.

To create a Windows build:

1.  Open **File → Build Profiles**.
2.  Select Windows.
3.  Configure the build settings.
4.  Click **Build**.

## Technical Notes

PongPing is an exercise in implementing the fundamentals of a simple
arcade game.

Rather than relying on Unity's built-in Rigidbody physics for the ball,
the project uses custom movement and collision handling.

Ball speed is capped to reduce the risk of tunneling through paddles
during collisions.

The project explores:

-   Unity GameObjects and components
-   C# scripting
-   2D movement and collision handling
-   Keyboard input
-   Game state and scoring
-   Building and distributing standalone applications

## License

The source code of PongPing is released under the **MIT License**.

You are free to use, modify and distribute the code, including for
commercial purposes, provided that the original copyright notice and
license are retained.

See [LICENSE](LICENSE) for details.

Third-party assets and dependencies remain subject to their respective
licenses.

## About

Developed by **Renaissance Dad BV** as part of the Programming PRO1
course at Thomas More.

**[Play PongPing on itch.io](https://renaissance-dad.itch.io/pongping)**

Because every programmer should probably build Pong at least once.

Have fun. And try not to lose to a rectangle.

