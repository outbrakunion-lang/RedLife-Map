# RedLife Map

A persistent minimap and full map for **Red Life**. Press **M** for the full map with a player marker and marked work and earning locations. The map stays readable at night.

![Full map with earning-location markers](docs/map-full.png)
![Minimap near the house](docs/map-minimap.png)

**[Download the ready-to-install mod 0.4.0](https://github.com/outbrakunion-lang/RedLife-Map/releases/download/v0.4.0/RedLifeMap-0.4.0.zip)**

Tested environment: Windows x64, Red Life on Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793. Mod version: **0.4.0**.

## Installation (Windows, step by step)

**BepInEx, Unity libraries and the actual mod are separate downloads.** GitHub's `Code → Download ZIP` downloads source code, not a ready-to-install mod.

1. In Steam, go to Library → Red Life → gear icon → Manage → Browse local files. This opens the folder containing `Red Life.exe`. Close the game.
2. Download [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Open the ZIP and **extract all its contents directly into the folder containing `Red Life.exe`**, without an extra nested folder. Skip this step if a compatible BepInEx installation is already present.
3. Download [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Create `unity-libs` inside `BepInEx` if needed. Move the downloaded ZIP into that folder **without extracting it**. Its filename must be `6000.3.23.zip`. No renaming is needed if the name is already correct; avoid `.zip.zip`. Skip downloading it again if it is already there.
4. Separately download [RedLifeMap-0.4.0.zip — the actual mod](https://github.com/outbrakunion-lang/RedLife-Map/releases/download/v0.4.0/RedLifeMap-0.4.0.zip). Locate **both** `RedLifeMap.dll` and `RedLifeMap.png` inside the ZIP. The mod DLL is not included in BepInEx, the Unity libraries, or the GitHub source-code ZIP.
5. Create `BepInEx/plugins/` if missing. Extract both files into `BepInEx/plugins/`. Keep them side by side. Do not omit or rename the PNG. When updating, back up old mod files outside plugins and keep only one copy of each plugin DLL.
6. Launch the game. The first BepInEx IL2CPP launch may take longer while interop assemblies are generated. Load the world: the minimap appears automatically; **M** opens the full map. Look for `Loading [Red Life Map 0.4.0]` and `Map image loaded: 998x999` in the log.

### Expected folder layout

```text
Red Life/
├── Red Life.exe
├── winhttp.dll
├── doorstop_config.ini
└── BepInEx/
    ├── core/
    ├── unity-libs/
    │   └── 6000.3.23.zip
    └── plugins/
        ├── RedLifeMap.dll
        └── RedLifeMap.png
```

Only relevant installation files are shown. `winhttp.dll` and `doorstop_config.ini` must be beside the EXE, not inside an extra archive folder.

### Troubleshooting

- Missing DLL: make sure you downloaded the actual mod ZIP from Releases, not the source-code archive.
- Missing `BepInEx/LogOutput.log`: check the BepInEx extraction and the game folder.
- Mod not loading: share `BepInEx/LogOutput.log` and a screenshot of the plugins folder; check for duplicate DLLs and verify game-version compatibility.
- To uninstall, close the game. Delete only `BepInEx/plugins/RedLifeMap.dll` and `BepInEx/plugins/RedLifeMap.png`. Do not remove BepInEx if other mods use it.

## Control
M - Expand/Collapse the map

See [installation and removal](docs/INSTALL.md) and [release verification](docs/RELEASE.md). Source is in `src/`. The repository and mod release contain no BepInEx, Unity, or game DLLs.

Earning-location coordinates may need updating after a game update. Code is [MIT](LICENSE); see [asset rights](docs/ASSETS.md) and [third-party notices](docs/THIRD-PARTY.md).
