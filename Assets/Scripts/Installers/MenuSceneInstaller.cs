using UnityEngine;
using Zenject;

namespace UI.MVVM
{
    public class MenuSceneInstaller : MonoInstaller
    {
        [SerializeField] private MainMenuLogic mainMenuLogic;

        public override void InstallBindings()
        {
            Container.Inject(mainMenuLogic);
        }
    }

}