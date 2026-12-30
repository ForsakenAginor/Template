# Локальные сохранения

- `SaveData` объединяет настройки `GameSettings` и прогресс `PlayerData`.
- `SaveDataProvider` хранит общие данные в ProjectContext и загружает их при первом обращении к `EnsureLoadedAsync`.
- `DataSerializer<T>` переводит данные в JSON и обратно. `ISaveLoadService` задаёт операции хранилища. `PlayerPrefsSaveLoadService` читает и записывает ключ `SavedData`.
- `GameSaveService` координирует загрузку модулей `IDataSaveLoadService`, объединяет запросы `RequestSave()` и завершает запись перед сменой сцены.
- `AudioSaveLoadService` применяет и собирает значения трёх слайдеров громкости.
- `GameSaveRequestAggregator` связывает `SettingsMenuView.CloseRequested` с `GameSaveService.RequestSave()` и снимает подписку при остановке.
