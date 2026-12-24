# Taki Desktop (`Taki.exe`)

Standalone Windows `.exe` wrapper for the classic Hebrew **Taki** Flash game (`טאקי.swf`), powered by [Ruffle](https://ruffle.rs/).

![Main menu](docs/screenshots/menu.png)
![Game in progress](docs/screenshots/game.png)

## Features
- **Single-file `.exe`** — No Flash Player, browser, or extra installation required.
- **Offline play only** — The online lobby was removed; the game runs fully on your PC.
- **Computer opponents** — 2-player or 4-player games against the computer.
- **Difficulty levels (1–5)** — The computer gets stronger as you win and weaker when it wins. Your level is saved and shown in the top-left corner.
- **Hebrew UI texts** — Game messages ship with the exe (`info.xml`), so no "not found" messages.
- **4K-ready window** — The window fills your monitor up to 3840×2160 and keeps the original aspect ratio. Vector graphics are rendered at the window size with best-quality anti-aliasing.
- **Zero console window** — Launches directly into the game window.
- **Persistent saves** — Game data is stored under `%LOCALAPPDATA%\TakiDesktop\saves`.

## Download & Play
Download the latest `Taki.exe` from the [Releases](../../releases) page and double-click it to play.

## How the levels work
- Level 1 is the easiest. The computer sometimes plays a random valid card instead of its best one (50% of the time at level 1, down to 10% at level 4 and never at level 5).
- After you win a game, the level goes up by 1 (max 5). After the computer wins, the level goes down by 1 (min 1).
- The level is stored in `%LOCALAPPDATA%\TakiDesktop\saves` (Flash shared object `taki_progress`).

## Build from Source
Requirements:
- Windows (x64)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- PowerShell

Run:
```powershell
./scripts/build.ps1
```
The script automatically downloads Ruffle (`v0.8.0`), embeds `assets/taki.swf`, `assets/info.xml` and `ruffle.exe`, and outputs `dist/Taki.exe`.

### Changing the game (`assets/taki.swf`)
The SWF was edited with [JPEXS FFDec](https://github.com/jindrapetrik/jpexs-decompiler). The patched scripts are:
- `frame_1` (main timeline): the online game mode is disabled in `gameModes_array`; the level system (`updateProgress`, `aiLevel`, level label) lives here.
- `DefineSprite_664_lobby/frame_1`: hides the online button and its artwork in the mode menu.
- `__Packages/AI.as`: `mistakeChance()` and the random-card mistake per level.
- `__Packages/GameManager.as`: calls `updateProgress` when a game ends.

## Project Structure
```text
├── assets/
│   ├── icon.ico            # Application icon
│   ├── info.xml            # Hebrew UI messages loaded by the game
│   └── taki.swf            # Taki Flash game (patched)
├── docs/
│   └── screenshots/        # Screenshots used in this README
├── scripts/
│   └── build.ps1           # Automated build script
├── src/
│   └── TakiLauncher/
│       ├── Program.cs      # Launcher, resource extractor and 4K window sizing
│       └── TakiLauncher.csproj
```

## תנאי שימוש ופרטיות | Terms and Privacy

[תנאי שימוש | Terms of Use](TERMS.md) · [מדיניות פרטיות | Privacy Policy](PRIVACY.md)
