# Taki Desktop (`טאקי.exe`)

Standalone Windows `.exe` wrapper for the classic Hebrew **Taki** Flash game (`טאקי.swf`), powered by [Ruffle](https://ruffle.rs/).

## Features
- **Single-file `.exe`** — No Flash Player, browser, or extra installation required.
- **Zero console window** — Launches directly into the game window (`1004×623`, `--no-gui`).
- **Persistent saves** — Game data is stored cleanly under `%LOCALAPPDATA%\TakiDesktop\saves`.
- **Automated builds** — Includes a PowerShell build script and GitHub Actions workflow.

## Download & Play
Download the latest `Taki.exe` from the [Releases](../../releases) page and double-click it to play.

## Build from Source
Requirements:
- Windows (x64)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- PowerShell

Run:
```powershell
./scripts/build.ps1
```
The script automatically downloads Ruffle (`v0.8.0`), embeds `assets/taki.swf` and `ruffle.exe`, and outputs `dist/Taki.exe`.

## Project Structure
```text
├── assets/
│   ├── icon.ico            # Application icon
│   └── taki.swf            # Original Taki Flash game
├── scripts/
│   └── build.ps1           # Automated build script
├── src/
│   └── TakiLauncher/
│       ├── Program.cs      # Launcher & resource extractor
│       └── TakiLauncher.csproj
└── .github/
    └── workflows/
        └── build.yml       # CI build & release workflow
```

## תנאי שימוש ופרטיות | Terms and Privacy

[תנאי שימוש | Terms of Use](TERMS.md) · [מדיניות פרטיות | Privacy Policy](PRIVACY.md)
