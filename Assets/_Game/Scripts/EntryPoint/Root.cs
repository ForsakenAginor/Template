using System.Collections;
using Cysharp.Threading.Tasks;
using Source.Scripts.AudioLogic;
using Source.Scripts.DI.Services.Boot;
using Source.Scripts.DI.Services.Game.FSE;
using Source.Scripts.General;
using Source.Scripts.SaveSystem.Services;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Source.Scripts.EntryPoint
{
    public class Root : MonoBehaviour
    {
        [Header("Other")]
        [SerializeField] private AudioSaveLoadService _soundInitializer;
        [SerializeField] private Button _closeButton;

        private ISceneChanger _sceneChanger;
        private GameSaveService _gameSaveService;
        private GameSaveRequestAggregator _saveRequests;
        private bool _isLeaving;
        private HealthVignetteEffect _healthVignette;
        private NoiceVignetteEffect _noiceVignette;

        [Inject]
        public void Construct(ISceneChanger sceneChanger,
            GameSaveService gameSaveService, GameSaveRequestAggregator saveRequests,
            HealthVignetteEffect healthVignette, NoiceVignetteEffect noiceVignette)
        {
            _sceneChanger = sceneChanger;
            _gameSaveService = gameSaveService;
            _saveRequests = saveRequests;
            _healthVignette = healthVignette;
            _noiceVignette = noiceVignette;

            _healthVignette.Enable();
            _noiceVignette.Enable();
        }

        private IEnumerator Start()
        {
            yield return _gameSaveService.Load(destroyCancellationToken, _soundInitializer);
            _saveRequests.Start();

            _closeButton.onClick.AddListener(OnCloseButtonClick);
            _sceneChanger.FadeOut();
            Time.timeScale = 1f;
        }

        private void OnDestroy()
        {
            _saveRequests?.Stop();
            _healthVignette.Disable();
            _noiceVignette.Disable();
            _closeButton.onClick.RemoveListener(OnCloseButtonClick);
        }

        private void OnCloseButtonClick()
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
                _sceneChanger.LoadScene(Scenes.Menu.ToString());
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
    }
}
