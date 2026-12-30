using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Source.Scripts.DI.Services.Global
{
    public interface IMusicPlayer
    {
        public void Pause();

        public void PlayBossFightMusic();

        public void PlayPlaylistMusic();

        public void Resume();
    }

    public class MusicPlayer : MonoBehaviour, IMusicPlayer
    {
        [SerializeField] private AudioClip _bossFightClip;
        [SerializeField] private AudioClip[] _clips;
        [SerializeField] private AudioSource _source;
        [SerializeField, Min(0f)] private float _fadeOutDuration = 0.5f;
        [SerializeField, Min(0f)] private float _fadeInDuration = 0.5f;

        private readonly Queue<AudioClip> _clipQueue = new();
        private bool _isReady;
        private bool _isBossFightRequested;
        private bool _isBossFightAvailable;
        private bool _isPlayingBossFight;
        private bool _isPaused;
        private float _baseVolume;
        private float _fadeVolume = 1f;

        private void Awake()
        {
            _baseVolume = _source.volume;
        }

        private void Start()
        {
            StartMusicAfterPreloadAsync(destroyCancellationToken).Forget();
        }

        private void Update()
        {
            if (_isReady == false)
                return;

            bool shouldPlayBossFight = _isBossFightRequested && _isBossFightAvailable;

            if (shouldPlayBossFight != _isPlayingBossFight)
            {
                if (_source.isPlaying)
                    FadeTo(0f, _fadeOutDuration);

                if (_source.isPlaying == false || _fadeVolume == 0f)
                    PlayMusic(shouldPlayBossFight, _fadeInDuration > 0f ? 0f : 1f);

                return;
            }

            FadeTo(1f, _fadeInDuration);

            if (_isPlayingBossFight == false && _source.isPlaying == false && _clipQueue.Count > 0)
                PlayMusic(false, _fadeVolume);
        }

        public void Pause()
        {
            _isPaused = true;
            ApplyVolume();
        }

        public void Resume()
        {
            _isPaused = false;
            ApplyVolume();
        }

        public void PlayBossFightMusic()
        {
            _isBossFightRequested = true;
        }

        public void PlayPlaylistMusic()
        {
            _isBossFightRequested = false;
        }

        private async UniTask StartMusicAfterPreloadAsync(CancellationToken token)
        {
            foreach (AudioClip clip in _clips ?? System.Array.Empty<AudioClip>())
            {
                if (await TryPreloadClipAsync(clip, token))
                    _clipQueue.Enqueue(clip);
            }

            _isBossFightAvailable = await TryPreloadClipAsync(_bossFightClip, token);

            await UniTask.NextFrame(cancellationToken: token);
            PlayMusic(_isBossFightRequested && _isBossFightAvailable, 1f);
            _isReady = true;
        }

        private static async UniTask<bool> TryPreloadClipAsync(AudioClip clip, CancellationToken token)
        {
            if (clip == null)
                return false;

            if (clip.loadState == AudioDataLoadState.Unloaded && clip.LoadAudioData() == false)
                return false;

            while (clip.loadState == AudioDataLoadState.Loading)
                await UniTask.NextFrame(cancellationToken: token);

            return clip.loadState == AudioDataLoadState.Loaded;
        }

        private void PlayMusic(bool playBossFight, float fadeVolume)
        {
            AudioClip nextClip = playBossFight ? _bossFightClip : null;

            if (playBossFight == false && _clipQueue.TryDequeue(out AudioClip playlistClip))
            {
                nextClip = playlistClip;
                _clipQueue.Enqueue(playlistClip);
            }

            _source.Stop();
            _source.clip = nextClip;
            _source.loop = playBossFight;
            _isPlayingBossFight = playBossFight;
            _fadeVolume = fadeVolume;
            ApplyVolume();

            if (nextClip != null)
                _source.Play();
        }

        private void FadeTo(float targetVolume, float duration)
        {
            if (_fadeVolume == targetVolume)
                return;

            _fadeVolume = duration > 0f
                ? Mathf.MoveTowards(_fadeVolume, targetVolume, Time.unscaledDeltaTime / duration)
                : targetVolume;
            ApplyVolume();
        }

        private void ApplyVolume()
        {
            _source.volume = _isPaused ? 0f : _baseVolume * _fadeVolume;
        }
    }
}
