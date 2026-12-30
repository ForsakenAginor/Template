using System.Collections;
using Cysharp.Threading.Tasks;
using Source.Scripts.AudioLogic;
using Source.Scripts.DI.Services.Boot;
using Source.Scripts.General;
using Source.Scripts.Localization;
using Source.Scripts.SaveSystem.Services;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Source.Scripts.EntryPoint
{
    public class MainMenuRoot : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private AudioSaveLoadService _soundInitializer;

        [Header("Localization")]
        [SerializeField] private Button _toEnglish;
        [SerializeField] private Button _toRussian;

        private LanguageChanger _languageChanger;
        private ISceneChanger _sceneChanger;
        private GameSaveService _gameSaveService;
        private GameSaveRequestAggregator _saveRequests;
        private bool _isLeaving;

        [Inject]
        public void Construct(ISceneChanger sceneChanger, GameSaveService gameSaveService,
            GameSaveRequestAggregator saveRequests, LanguageChanger languageChanger)
        {
            _sceneChanger = sceneChanger;
            _gameSaveService = gameSaveService;
            _saveRequests = saveRequests;
            _languageChanger = languageChanger;
        }

        private IEnumerator Start()
        {
            yield return _gameSaveService.Load(destroyCancellationToken, _soundInitializer);
            _saveRequests.Start();

            _toEnglish.onClick.AddListener(ChangeLanguageToEnglish);
            _toRussian.onClick.AddListener(ChangeLanguageToRussian);
            _playButton.onClick.AddListener(OnPlayButtonClick);

            _sceneChanger.FadeOut();
            Time.timeScale = 1f;
        }

        private void OnDestroy()
        {
            _saveRequests?.Stop();
            _toEnglish.onClick.RemoveListener(ChangeLanguageToEnglish);
            _toRussian.onClick.RemoveListener(ChangeLanguageToRussian);

            _playButton.onClick.RemoveListener(OnPlayButtonClick);
        }

        private void OnPlayButtonClick()
        {
            if (_isLeaving)
                return;

            _isLeaving = true;
            ChangeSceneAsync().Forget();
        }

        private async UniTask ChangeSceneAsync()
        {
            _saveRequests.Stop();

            try
            {
                await _gameSaveService.SaveAndStopAsync();
                _sceneChanger.LoadScene(Scenes.Game.ToString());
            }
            catch
            {
                if (this != null)
                {
                    _isLeaving = false;
                    _saveRequests.Start();
                }

                throw;
            }
        }

        private void ChangeLanguageToRussian()
        {
            _languageChanger.SetLanguage(LanguageType.Russian);
        }

        private void ChangeLanguageToEnglish()
        {
            _languageChanger.SetLanguage(LanguageType.English);
        }
    }
}
