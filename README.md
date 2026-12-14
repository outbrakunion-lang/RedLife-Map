# RedLife Map

Мини-карта и полная карта для **Red Life**. Полная карта открывается клавишей **M**; на ней есть метка игрока и отмеченные места работы и заработка. Карта остаётся читаемой ночью.

**[Скачать готовый мод 0.4.0](https://github.com/outbrakunion-lang/RedLife-Map/releases/download/v0.4.0/RedLifeMap-0.4.0.zip)**

Проверенная среда: Windows x64, Red Life на Unity 6000.3.23f1 (IL2CPP), BepInEx 6.0.0-be.793. Версия мода: **0.4.0**. Мод не требует RedLife Loose Bolts.

## Установка

1. Установите [BepInEx 6 Unity IL2CPP Windows x64 be.793](https://builds.bepinex.dev/projects/bepinex_be/793/BepInEx-Unity.IL2CPP-win-x64-6.0.0-be.793%2Bdbc82f0.zip) в папку с `Red Life.exe`.
2. Скачайте [unity-libs 6000.3.23](https://unity.bepinex.dev/libraries/6000.3.23.zip) и сохраните ZIP без распаковки как `BepInEx/unity-libs/6000.3.23.zip`.
3. Из скачанного архива карты скопируйте **оба** файла `RedLifeMap.dll` и `RedLifeMap.png` в `BepInEx/plugins/`.
4. Запустите игру. В `BepInEx/LogOutput.log` проверьте `Loading [Red Life Map 0.4.0]` и `Map image loaded: 998x999`.

Подробности: [установка и удаление](docs/INSTALL.md), [состав релиза и проверка](docs/RELEASE.md). [English README](README.en.md).

## Исходники и ограничения

`src/Plugin.cs` — код мода; `src/RedLifeMap.png` — изображение карты; `src/RedLifeMap.csproj` — проект .NET 6. Пакеты BepInEx, Unity и игровые DLL в репозиторий и релиз мода не включены.

Координаты мест заработка фиксированы для исследованной версии игры. После обновления игры их может потребоваться уточнить. Изображение карты основано на предоставленном пользователем снимке игрового мира и не является официальной картой Red Life. Код распространяется по [MIT](LICENSE); [права на изображение](docs/ASSETS.md) и [сторонние зависимости](docs/THIRD-PARTY.md) описаны отдельно.
