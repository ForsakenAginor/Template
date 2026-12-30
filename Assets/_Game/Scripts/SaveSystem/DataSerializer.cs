using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

namespace Source.Scripts.SaveSystem
{
    public class DataSerializer<T>
    {
        private readonly ISaveLoadService _saveLoadService;

        public DataSerializer(ISaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService != null ? saveLoadService : throw new ArgumentNullException(nameof(saveLoadService));
        }

        public async UniTask<T> LoadDataAsync(CancellationToken cancellationToken)
        {
            string json = await _saveLoadService.GetSavedInfoAsync(cancellationToken);

            if (json == null)
                return default;

            SerializableT document = JsonConvert.DeserializeObject<SerializableT>(json);

            if (document == null)
                throw new JsonSerializationException("Invalid save document.");

            return document.Content;
        }

        public UniTask SaveDataAsync(T data, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SerializableT document = new() { Content = data };
            string json = JsonConvert.SerializeObject(document, new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

            return _saveLoadService.SaveInfoAsync(json, cancellationToken);
        }

        [Serializable]
        private class SerializableT
        {
            public T Content;
        }
    }
}
