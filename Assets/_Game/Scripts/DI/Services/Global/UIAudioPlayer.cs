using UnityEngine;

namespace Source.Scripts.DI.Services.Global
{
    public interface IUIAudioPlayer
    {
        public void Play(UIAudioType type);
    }

    public enum UIAudioType
    {
        ButtonClick,
        ButtonHighlight,
        OpenPanel,
        ClosePanel,
        Switcher,
        TabSwitch,
        SuccessEvent,
        FailureEvent,
        None
    }

    public class UIAudioPlayer : MonoBehaviour, IUIAudioPlayer
    {
        [SerializeField] private AudioSource _buttonClick;
        [SerializeField] private AudioSource _buttonHighlight;
        [SerializeField] private AudioSource _openPanel;
        [SerializeField] private AudioSource _closePanel;
        [SerializeField] private AudioSource _switcher;
        [SerializeField] private AudioSource _tabSwitch;
        [SerializeField] private AudioSource _successEvent;
        [SerializeField] private AudioSource _failureEvent;

        public void Play(UIAudioType type)
        {
            var source = type switch
            {
                UIAudioType.ButtonClick => _buttonClick,
                UIAudioType.ButtonHighlight => _buttonHighlight,
                UIAudioType.OpenPanel => _openPanel,
                UIAudioType.ClosePanel => _closePanel,
                UIAudioType.Switcher => _switcher,
                UIAudioType.TabSwitch => _tabSwitch,
                UIAudioType.SuccessEvent => _successEvent,
                UIAudioType.FailureEvent => _failureEvent,
                _ => null
            };

            if (source != null)
                source.Play();
        }
    }
}
