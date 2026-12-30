using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using Source.Scripts.DI.Services.Boot;
using Source.Scripts.Localization;

namespace Source.Scripts.SaveSystem.Services
{
    public sealed class GameSaveService
    {
        private readonly SaveDataProvider _provider;
        private readonly LanguageChanger _languageChanger;
        private IDataSaveLoadService[] _modules;
        private CancellationToken _sceneToken;
        private bool _pending;
        private bool _stopping;

        public GameSaveService(SaveDataProvider provider, LanguageChanger languageChanger)
        {
            _provider = provider;
            _languageChanger = languageChanger;
        }

        public bool IsLoaded { get; private set; }

        public IEnumerator Load(CancellationToken sceneToken, params IDataSaveLoadService[] modules)
        {
            _sceneToken = sceneToken;
            yield return _provider.EnsureLoadedAsync(sceneToken).ToCoroutine();
            sceneToken.ThrowIfCancellationRequested();
            _languageChanger.ApplySavedLanguage();
            _modules = modules;

            foreach (IDataSaveLoadService module in _modules)
            {
                if (module.IsInited == false)
                    module.Init(_provider.PlayerSavedData);

                yield return module.Load();
            }

            IsLoaded = true;
        }

        public void RequestSave()
        {
            if (IsLoaded == false || _pending || _stopping || _sceneToken.IsCancellationRequested)
                return;

            _pending = true;
            SaveNextFrameAsync().Forget();
        }

        public async UniTask SaveAndStopAsync()
        {
            if (IsLoaded == false || _stopping)
                return;

            _stopping = true;

            try
            {
                await WriteAsync();
            }
            catch
            {
                _stopping = false;
                throw;
            }
        }

        private async UniTask SaveNextFrameAsync()
        {
            await UniTask.NextFrame(cancellationToken: _sceneToken);
            _pending = false;

            if (_stopping == false)
                await WriteAsync();
        }

        private UniTask WriteAsync()
        {
            foreach (IDataSaveLoadService module in _modules)
                module.Save();

            return _provider.SaveAsync(_sceneToken);
        }
    }
}
