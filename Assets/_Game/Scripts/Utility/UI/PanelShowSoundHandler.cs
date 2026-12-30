using Source.Scripts.DI.Services.Global;
using UnityEngine;
using Zenject;

namespace Source.Scripts.Utility.UI
{
    [DisallowMultipleComponent]
    public sealed class PanelShowSoundHandler : MonoBehaviour
    {
        [SerializeField] private UIAudioType _sound = UIAudioType.None;

        private IUIAudioPlayer _audioPlayer;

        private void OnEnable() => _audioPlayer?.Play(_sound);

        [Inject]
        private void Construct(IUIAudioPlayer audioPlayer) => _audioPlayer = audioPlayer;
    }
}
