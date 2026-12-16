# RedLife Map

Мини-карта и полная карта для **Red Life**. Полная карта открывается клавишей **M**; на ней есть метка игрока и отмеченные места работы и заработка. Карта остаётся читаемой ночью.

![Полная карта с отметками мест заработка](docs/map-full.png)
![Мини-карта рядом с домом](docs/map-minimap.png)

**[Скачать готовый мод 0.4.0](https://github.com/outbrakunion-lang/RedLife-Map/releases/download/v0.4.0/RedLifeMap-0.4.0.zip)**

Проверенная среда: Windows x64, Red Life на Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793. Версия мода: **0.4.0**.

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

Подробности: [установка и удаление](docs/INSTALL.md), [состав релиза и проверка](docs/RELEASE.md). [English README](README.en.md).

## Управление
М - Развернуть/Свернуть карту

## Исходники и ограничения

`src/Plugin.cs` — код мода; `src/RedLifeMap.png` — изображение карты; `src/RedLifeMap.csproj` — проект .NET 6. Пакеты BepInEx, Unity и игровые DLL в репозиторий и релиз мода не включены.

Координаты мест заработка фиксированы для исследованной версии игры. Код распространяется по [MIT](LICENSE); [права на изображение](docs/ASSETS.md) и [сторонние зависимости](docs/THIRD-PARTY.md) описаны отдельно.
