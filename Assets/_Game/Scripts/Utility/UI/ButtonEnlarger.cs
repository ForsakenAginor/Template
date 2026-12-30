using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Source.Scripts.Utility.UI
{
    public class ButtonEnlarger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _enlargeScale = Vector3.one * 1.05f;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void Start()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(OnClick);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_button != null && _button.interactable == false)
                return;

            _target.localScale = _enlargeScale;
        }

        public void OnPointerExit(PointerEventData eventData) => ResetScale();

        private void OnClick() => ResetScale();

        private void ResetScale() => _target.localScale = Vector3.one;
    }
}
