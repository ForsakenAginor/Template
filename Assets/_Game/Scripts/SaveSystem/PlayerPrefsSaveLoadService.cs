using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Source.Scripts.SaveSystem
{
    public class PlayerPrefsSaveLoadService : ISaveLoadService
    {
        public const string DefaultKey = "SavedData";

        private readonly string _playerPrefsKey;

        public PlayerPrefsSaveLoadService(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException(nameof(key));

            _playerPrefsKey = key;
        }

        public UniTask<string> GetSavedInfoAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string value = PlayerPrefs.HasKey(_playerPrefsKey) ? PlayerPrefs.GetString(_playerPrefsKey) : null;
            return UniTask.FromResult(value);
        }

        public UniTask SaveInfoAsync(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentNullException(nameof(value));

            cancellationToken.ThrowIfCancellationRequested();
            PlayerPrefs.SetString(_playerPrefsKey, value);
            PlayerPrefs.Save();
            return UniTask.CompletedTask;
        }
    }
}
