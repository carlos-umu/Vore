# Vore · Maze arcade game in C#

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?logo=dotnet)
![Raylib](https://img.shields.io/badge/Raylib--cs-7.0-black)
![Levels](https://img.shields.io/badge/levels-50-e63946)

Vore is a personal project: a maze arcade game written in **C#** with **Raylib-cs**. You move through tile-based mazes, collect food to fill the progress bar and avoid enemies that wander around and start chasing you as soon as they can see you. It has **50 levels**, a level selector, and win and game-over screens.

> 🇪🇸 Vore es un proyecto personal: un juego arcade de laberintos hecho en C# con Raylib-cs, con 50 niveles, enemigos con IA de patrulla y persecución, y selector de niveles.

![Gameplay](docs/screenshots/04-level4.png)

## How to play

- Move with **WASD** or the **arrow keys**.
- Each piece of food is worth 10 points. Reach **100 points** to clear the level and unlock the next one. Food respawns in a random free tile, so the run is different every time.
- If an enemy touches you, it is game over.
- **Enter** to start or continue, **Esc** to go back or quit.

## Screenshots

| Main menu | Level selector |
|---|---|
| ![Menu](docs/screenshots/01-menu.png) | ![Level selector](docs/screenshots/02-selector.png) |
| **Level 1** | **Level 8** |
| ![Level 1](docs/screenshots/03-level1.png) | ![Level 8](docs/screenshots/05-level8.png) |

## Technical highlights

- **State machine**: `GameState` drives the menu, level selector, gameplay, win and game-over screens from a single game loop.
- **Data-driven levels**: the 50 maps are defined as text matrices (`X` = wall, space = free tile) and turned into walls and spawn points at load time.
- **Enemy AI**: enemies patrol and change direction when they hit a wall. When the player is within range and **in line of sight**, they chase. Line of sight is checked by casting a segment against the edges of every wall.
- **Collision system**: circle-vs-rectangle collisions against walls, and circle-vs-circle collisions for food and enemies.
- **Rendering**: sprites are scaled with `DrawTexturePro` to the 60×60 tile grid, so what you see matches the collision logic. The game runs fullscreen at 60 FPS.
- **Resource management**: textures are loaded once and reused through `SpriteManager`.

## Getting started

**Requirements:** [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/carlos-umu/Vore.git
cd Vore/Vore
dotnet run
```

The game assets are copied next to the executable when you build, so it runs from any folder or IDE (VS Code, Visual Studio, Rider or the terminal).

## Project structure

```text
Vore/
├── Assets/      # Sprites (player, enemy, walls, food)
├── Levels/      # Levels.cs: the 50 maps as text matrices
├── Model/       # Player, Enemy (AI), Food, Wall, SpriteManager
├── Screens/     # Menu, LevelSelector, Game, Win, GameOver + GameState
└── Launcher.cs  # Entry point and main loop
```

## Author

**Carlos Pérez Pérez** · [@carlos-umu](https://github.com/carlos-umu) · [LinkedIn](https://www.linkedin.com/in/carlos-perezperez/)
