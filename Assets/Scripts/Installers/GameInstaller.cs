using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace UI.MVVM
{
    public class GameInstaller : MonoInstaller
    {
        public Transform mainTower;

        public override void InstallBindings()
        {
            Container.Bind<Transform>().WithId("MainTower").FromInstance(mainTower).AsSingle();
            Container.Bind<ResourceSetZero>().AsSingle();
        }
    }
}