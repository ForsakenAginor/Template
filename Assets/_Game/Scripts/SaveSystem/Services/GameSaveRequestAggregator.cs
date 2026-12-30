using System;
using Source.Scripts.UI;

namespace Source.Scripts.SaveSystem.Services
{
    public sealed class GameSaveRequestAggregator : IDisposable
    {
        private readonly GameSaveService _saveService;
        private readonly SettingsMenuView _settingsMenu;
        private bool _isStarted;

        public GameSaveRequestAggregator(GameSaveService saveService, SettingsMenuView settingsMenu)
        {
            _saveService = saveService;
            _settingsMenu = settingsMenu;
        }

        public void Start()
        {
            if (_isStarted)
                return;

            _settingsMenu.CloseRequested += _saveService.RequestSave;
            _isStarted = true;
        }

        public void Stop()
        {
            if (_isStarted == false)
                return;

            _settingsMenu.CloseRequested -= _saveService.RequestSave;
            _isStarted = false;
        }

        public void Dispose() => Stop();
    }
}
