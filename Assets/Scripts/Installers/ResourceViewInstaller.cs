using Zenject;

namespace UI.MVVM
{
    public class ResourceViewInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ResourceModel>().AsSingle();
            Container.Bind<ResourceViewModel>().AsSingle();
        }
        
    }
}