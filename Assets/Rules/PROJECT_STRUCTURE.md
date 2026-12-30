# Структура Unity-шаблона

Обновляй карту при изменении каталогов, точек входа или регистраций. Пути указаны относительно `Assets/`.

## Каталоги

- `_Game/Scripts/` — код с пространствами имён `Source.Scripts.<Feature>`. В `DI/Installers/` находятся регистрации Zenject, в `DI/Services/` — сервисы Boot, Global, Menu и Game.
- `_Game/Scripts/AudioLogic/` — микшер, его слайдеры и модуль громкости. `UI/` — компоненты экранов. `Utility/UI/` — общие компоненты кнопок, панелей и переключения окон.
- `_Game/Scripts/Utility/` — пулы, конфигурации, генераторы, атрибуты инспектора и общие типы. Инструменты Unity Editor живут в каталогах `Editor/`.
- Схемы классов — [локальные сохранения](../_Game/Scripts/SaveSystem/AGENTS.md) и [локализация](../_Game/Scripts/Localization/AGENTS.md).
- `_Game/Scripts/General/`, `Input/` и `Cheats/` — общие типы, обёртки ввода и отладка. Для генерации ввода меняй исходный `.inputactions`.
- `_Game/Prefabs/` — префабы DI, UI и локализации. `_Game/Resources/ProjectContext.prefab` — общий контекст приложения и вложенный префаб переводов.
- Шрифты, модели, шейдеры, материалы, текстуры и аудио размещай в каталогах своего типа внутри `_Game/`. В `Scenes/` лежат сцены, в `Settings/` — настройки рендеринга.
- `Plugins/` — сторонние библиотеки. Зависимости Package Manager описаны в корневом `Packages/manifest.json`.

## Запуск и регистрации

1. `Scenes/BootsTrap.unity` открывает `Menu`. Код входа находится в `_Game/Scripts/EntryPoint/`. `ProjectContext` создаётся Zenject при запуске сцен с `SceneContext`.
2. `BootsTrapInstaller` регистрирует смену сцен, общие конфигурации, генератор с seed, провайдер локальных данных и `LanguageChanger`.
3. `MainMenuInstaller` и `GameSceneInstaller` подключают сервисы соответствующей сцены и `SaveSystemInstaller`. Последний связывает панель настроек, загрузку модулей и подписки на запросы записи.
4. `MainMenuRoot` в `Menu` и `Root` в `Game` ожидают завершения загрузки в корутине `Start()`. После этого включают обработчики интерфейса. Перед сменой сцены дожидаются финальной записи.
