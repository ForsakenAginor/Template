using System.Threading;
using Cysharp.Threading.Tasks;
using Source.Scripts.SaveSystem;

namespace Source.Scripts.DI.Services.Boot
{
    public sealed class SaveDataProvider
    {
        private readonly DataSerializer<SaveData> _serializer;

        public SaveDataProvider(DataSerializer<SaveData> serializer)
        {
            _serializer = serializer;
        }

        public SaveData PlayerSavedData { get; private set; }

        public async UniTask EnsureLoadedAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (PlayerSavedData != null)
                return;

            SaveData loaded = await _serializer.LoadDataAsync(cancellationToken);
            PlayerSavedData ??= loaded ?? new SaveData();
        }

        public UniTask SaveAsync(CancellationToken cancellationToken)
        {
            if (PlayerSavedData == null)
                throw new System.InvalidOperationException("Load the data before saving.");

            return _serializer.SaveDataAsync(PlayerSavedData, cancellationToken);
        }
    }
}
