using Source.Scripts.DI.Services.Global;
using UnityEngine;
using Zenject;

namespace Source.Scripts.DI.Installers
{
    public class MainMenuInstaller : MonoInstaller
    {
        [SerializeField] private UIAudioPlayer _uiAudioPlayerPrefab;
        [SerializeField] private MusicPlayer _musicPlayerPrefab;

        private ZenjectInstantiateWrapper _instantiateWrapper;

        public override void InstallBindings()
        {
            SaveSystemInstaller.Install(Container);
            BindInstantiateWrapper();
            BindCoroutineRunner();
            BindAudio();
        }

        private void BindCoroutineRunner()
        {
            ZenjectCoroutineRunner runner = new(this);

            Container
                .Bind<ICoroutineRunner>()
                .To<ZenjectCoroutineRunner>()
                .FromInstance(runner)
                .AsSingle()
                .NonLazy();
        }

        private void BindInstantiateWrapper()
        {
            _instantiateWrapper = new ZenjectInstantiateWrapper(Container);

            Container.Bind<IZenjectInstantiateWrapper>()
                .To<ZenjectInstantiateWrapper>()
                .FromInstance(_instantiateWrapper)
                .AsSingle()
                .NonLazy();
        }

        private void BindAudio()
        {
            Container
                .Bind<IUIAudioPlayer>()
                .To<UIAudioPlayer>()
                .FromComponentInNewPrefab(_uiAudioPlayerPrefab)
                .AsSingle()
                .NonLazy();

            Container
                .Bind<IMusicPlayer>()
                .To<MusicPlayer>()
                .FromComponentInNewPrefab(_musicPlayerPrefab)
                .AsSingle()
                .NonLazy();
        }
    }
}
