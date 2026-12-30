using System;
using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.UI
{
    public sealed class SettingsMenuView : MonoBehaviour
    {
        [SerializeField] private Button _closeButton;

        public event Action CloseRequested;

        private void Awake()
        {
            _closeButton.onClick.AddListener(RequestClose);
        }

        private void OnDestroy()
        {
            _closeButton.onClick.RemoveListener(RequestClose);
        }

        private void RequestClose() => CloseRequested?.Invoke();
    }
}
