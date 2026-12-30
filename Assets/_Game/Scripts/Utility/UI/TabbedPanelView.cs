using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Source.Scripts.Utility.UI
{
    public abstract class TabbedPanelView : MonoBehaviour
    {
        [FormerlySerializedAs("_filterButtons")]
        [SerializeField] private Button[] _tabButtons = Array.Empty<Button>();
        [SerializeField] private Button _closeButton;

        private UnityAction[] _tabClickHandlers;

        protected virtual void Awake()
        {
            _tabClickHandlers = new UnityAction[_tabButtons.Length];

            for (int index = 0; index < _tabButtons.Length; index++)
            {
                int tabIndex = index;
                UnityAction handler = () => SelectTab(tabIndex);
                _tabClickHandlers[index] = handler;
                _tabButtons[index].onClick.AddListener(handler);
            }

            if (_closeButton != null)
                _closeButton.onClick.AddListener(RequestClose);
        }

        protected virtual void OnDestroy()
        {
            for (int index = 0; index < _tabClickHandlers.Length; index++)
                _tabButtons[index].onClick.RemoveListener(_tabClickHandlers[index]);

            if (_closeButton != null)
                _closeButton.onClick.RemoveListener(RequestClose);
        }

        public event Action CloseRequested;

        public void ResetForOpen()
        {
            SelectTab(DefaultTabIndex);
            OnOpened();
        }

        protected virtual int DefaultTabIndex => 0;

        protected Button GetTabButton(int index) => _tabButtons[index];

        protected void SelectTab(int index)
        {
            if (index < 0 || index >= _tabButtons.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            OnTabSelected(index);
        }

        protected abstract void OnTabSelected(int index);

        protected virtual void OnOpened()
        {
        }

        private void RequestClose() => CloseRequested?.Invoke();
    }
}
