using Zenject;

namespace UI.MVVM
{
    public class ResourceAndResourceViewModelInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ResourceModel>().AsSingle();
            Container.Bind<ResourceViewModel>()
                .AsSingle()
                .WithArguments(Container.Resolve<ResourceModel>());
        }
        
    }
}