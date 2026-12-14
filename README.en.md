# RedLife Map

A persistent minimap and full map for **Red Life**. Press **M** for the full map with a player marker and marked work and earning locations. The map stays readable at night.

![Full map with earning-location markers](docs/map-full.png)
![Minimap near the house](docs/map-minimap.png)

**[Download the ready-to-install mod 0.4.0](https://github.com/outbrakunion-lang/RedLife-Map/releases/download/v0.4.0/RedLifeMap-0.4.0.zip)**

Tested environment: Windows x64, Red Life on Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793. Mod version: **0.4.0**. This mod does not require RedLife Loose Bolts.

## Install

1. Extract [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) next to `Red Life.exe`.
2. Save [unity-libs 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) without extracting it at `BepInEx/unity-libs/6000.3.23.zip`.
3. From the downloaded map archive, copy **both** `RedLifeMap.dll` and `RedLifeMap.png` to `BepInEx/plugins/`.
4. Launch the game and check `BepInEx/LogOutput.log` for `Loading [Red Life Map 0.4.0]` and `Map image loaded: 998x999`.

## Control
M - Expand/Collapse the map

See [installation and removal](docs/INSTALL.md) and [release verification](docs/RELEASE.md). Source is in `src/`. The repository and mod release contain no BepInEx, Unity, or game DLLs.

Earning-location coordinates may need updating after a game update. Code is [MIT](LICENSE); see [asset rights](docs/ASSETS.md) and [third-party notices](docs/THIRD-PARTY.md).
