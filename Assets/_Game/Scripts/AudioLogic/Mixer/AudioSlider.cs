using System;
using UnityEngine.UI;

namespace Source.Scripts.AudioLogic.Mixer
{
    public class AudioSlider : IDisposable
    {
        private readonly Slider _slider;
        private readonly AudioMixerHandler _mixerHandler;
        private readonly MixerGroups _group;

        public AudioSlider(Slider slider, AudioMixerHandler mixerHandler, MixerGroups group)
        {
            _slider = slider != null ? slider : throw new ArgumentNullException(nameof(slider));
            _mixerHandler = mixerHandler != null ? mixerHandler : throw new ArgumentNullException(nameof(mixerHandler));
            _group = group;
            ChangeVolume(slider.value);

            _slider.onValueChanged.AddListener(ChangeVolume);
        }

        public void Dispose()
        {
            _slider.onValueChanged.RemoveListener(ChangeVolume);
        }

        private void ChangeVolume(float value)
        {
            _mixerHandler.ChangeVolume(value, _group);
        }
    }
}
