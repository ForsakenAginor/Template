using Source.Scripts.SaveSystem.Services;
using Source.Scripts.UI;
using Zenject;

namespace Source.Scripts.DI.Installers
{
    public sealed class SaveSystemInstaller : Installer<SaveSystemInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<SettingsMenuView>().FromComponentInHierarchy().AsSingle();
            Container.Bind<GameSaveService>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameSaveRequestAggregator>().AsSingle();
        }
    }
}
