# Установка / Installation

Проверенная среда: Windows x64, Red Life Unity 6000.3.23f1 IL2CPP, BepInEx 6.0.0-be.793. Другие версии не подтверждены. / Reference environment: Windows x64, Red Life Unity 6000.3.23f1 IL2CPP, BepInEx 6.0.0-be.793. Other versions are unverified.

## Установка (Windows, пошагово)

**BepInEx, Unity libraries и сам мод скачиваются отдельно.** Кнопка GitHub `Code → Download ZIP` скачивает исходники, а не готовый мод.

1. В Steam: Библиотека → Red Life → шестерёнка → Управление → Просмотреть локальные файлы. Откроется папка с `Red Life.exe`. Закройте игру.
2. Скачайте [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip). Откройте ZIP и извлеките **всё содержимое непосредственно в папку с `Red Life.exe`**, без дополнительной вложенной папки. Если совместимый BepInEx уже установлен, повторять этот шаг не нужно.
3. Скачайте [Unity libraries 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip). Создайте внутри `BepInEx` папку `unity-libs`, если её нет. Переместите в неё скачанный ZIP **без распаковки**. Имя должно быть `6000.3.23.zip`. Если имя уже правильное, ничего не переименовывайте; избегайте `.zip.zip`. Если этот архив уже есть, повторно скачивать не нужно.
4. Скачайте отдельно [RedLifeMap-0.4.0.zip — готовый мод](https://github.com/outbrakunion-lang/RedLife-Map/releases/download/v0.4.0/RedLifeMap-0.4.0.zip). Внутри найдите **оба** файла: `RedLifeMap.dll` и `RedLifeMap.png`. DLL мода не входит в архив BepInEx, Unity libraries или ZIP исходников.
5. Создайте `BepInEx/plugins/`, если папки нет. Извлеките оба файла в `BepInEx/plugins/`. Они должны лежать рядом. Не пропускайте PNG и не переименовывайте его. При обновлении сохраните резервную копию старых файлов вне plugins; оставьте только одну копию каждой DLL мода.
6. Запустите игру. При первом запуске BepInEx IL2CPP генерирует interop-библиотеки, поэтому запуск может занять больше времени. Загрузите мир: мини-карта включается автоматически, **M** открывает полную карту. В журнале ожидаются `Loading [Red Life Map 0.4.0]` и `Map image loaded: 998x999`.

### Итоговая структура папок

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

Показаны только относящиеся к установке файлы. `winhttp.dll` и `doorstop_config.ini` должны лежать рядом с EXE, а не во вложенной папке архива.

### Если не работает

- Нет DLL: проверьте, что скачали именно архив мода из Releases, а не исходники.
- Нет `BepInEx/LogOutput.log`: проверьте распаковку BepInEx и правильность пути к игре.
- Мод не загрузился: пришлите `BepInEx/LogOutput.log` и скриншот папки plugins; проверьте отсутствие дублирующихся DLL и соответствие версии игры.
- Для удаления закройте игру. Удалите только `BepInEx/plugins/RedLifeMap.dll` и `BepInEx/plugins/RedLifeMap.png`. Не удаляйте BepInEx, если его используют другие моды.

---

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

