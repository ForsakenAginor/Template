using System.Collections;
using System.Collections.Generic;
using Source.Scripts.AudioLogic.Mixer;
using Source.Scripts.SaveSystem;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Source.Scripts.AudioLogic
{
    public class AudioSaveLoadService : MonoBehaviour, IDataSaveLoadService
    {
        [SerializeField] private AudioMixer _audioMixer;

        [Header("AudioSliders")]
        [SerializeField] private Slider _masterVolumeSlider;
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _effectsVolumeSlider;

        private readonly List<AudioSlider> _sliders = new();

        private SaveData _saveData;
        private bool _isInited;

        public bool IsLoaded { get; private set; }

        public bool IsInited => _isInited;

        private void OnDestroy()
        {
            foreach (AudioSlider slider in _sliders)
                slider.Dispose();
        }

        public void Init(SaveData saveData, IDataSaveLoadService[] dependentSystems = null)
        {
            if (IsInited)
                return;

            _saveData = saveData;

            AudioMixerHandler mixerHandler = new(_audioMixer);
            _sliders.Add(new AudioSlider(_masterVolumeSlider, mixerHandler, MixerGroups.MasterVolume));
            _sliders.Add(new AudioSlider(_musicVolumeSlider, mixerHandler, MixerGroups.MusicVolume));
            _sliders.Add(new AudioSlider(_effectsVolumeSlider, mixerHandler, MixerGroups.EffectsVolume));
            _isInited = true;
        }

        public IEnumerator Load()
        {
            _masterVolumeSlider.value = _saveData.GameSettings.AudioSettings.MasterVolume;
            _effectsVolumeSlider.value = _saveData.GameSettings.AudioSettings.EffectsVolume;
            _musicVolumeSlider.value = _saveData.GameSettings.AudioSettings.MusicVolume;
            IsLoaded = true;
            yield break;
        }

        public void Save()
        {
            _saveData.GameSettings.AudioSettings.MasterVolume = _masterVolumeSlider.value;
            _saveData.GameSettings.AudioSettings.EffectsVolume = _effectsVolumeSlider.value;
            _saveData.GameSettings.AudioSettings.MusicVolume = _musicVolumeSlider.value;
        }
    }
}
