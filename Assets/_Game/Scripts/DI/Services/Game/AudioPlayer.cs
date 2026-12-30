using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Source.Scripts.DI.Services.Game
{
    public class AudioPlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource[] _audioSourcesArray;
        [SerializeField] private AudioSource[] _prioritySources = Array.Empty<AudioSource>();

        private readonly Queue<AudioSource> _audioSources = new();
        private readonly Queue<AudioSource> _priorityPool = new();

        private void Awake()
        {
            foreach (AudioSource source in _audioSourcesArray ?? Array.Empty<AudioSource>())
            {
                if (source != null && _audioSources.Contains(source) == false)
                    _audioSources.Enqueue(source);
            }

            foreach (AudioSource source in _prioritySources ?? Array.Empty<AudioSource>())
            {
                if (source != null && _audioSources.Contains(source) == false && _priorityPool.Contains(source) == false)
                    _priorityPool.Enqueue(source);
            }
        }

        public void PlaySound(AudioClip clip, float volumeMultiplier = 1f, bool isRandomPitch = false, bool isImportant = false)
        {
            if (clip == null || volumeMultiplier == 0f)
                return;

            if (volumeMultiplier < 0f || volumeMultiplier > 1f)
                throw new ArgumentOutOfRangeException(nameof(volumeMultiplier));

            Queue<AudioSource> pool = isImportant && _priorityPool.Count > 0 ? _priorityPool : _audioSources;

            if (pool.TryDequeue(out AudioSource source) == false)
                return;

            float volume = source.volume;
            float pitch = source.pitch;
            source.clip = clip;
            source.volume = volume * volumeMultiplier;

            if (isRandomPitch)
                source.pitch = Random.Range(0.75f, 1.15f);

            source.Play();
            ReturnToPoolAsync(source, volume, pitch, pool).Forget();
        }

        private async UniTask ReturnToPoolAsync(AudioSource source, float volume, float pitch, Queue<AudioSource> pool)
        {
            while (source != null && source.isPlaying)
                await UniTask.NextFrame(cancellationToken: destroyCancellationToken);

            if (source == null)
                return;

            source.pitch = pitch;
            source.volume = volume;
            pool.Enqueue(source);
        }
    }
}
