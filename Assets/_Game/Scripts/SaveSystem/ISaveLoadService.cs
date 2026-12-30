using System.Threading;
using Cysharp.Threading.Tasks;

namespace Source.Scripts.SaveSystem
{
    public interface ISaveLoadService
    {
        public UniTask<string> GetSavedInfoAsync(CancellationToken cancellationToken);

        public UniTask SaveInfoAsync(string value, CancellationToken cancellationToken);
    }
}
