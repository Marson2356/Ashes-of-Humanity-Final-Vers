using UnityEngine;
using Zenject;

namespace UI.MVVM
{
    public class StructureHealthBar : MonoInstaller
    {
        [SerializeField] private GameObject _healthBarPrefab;

        public override void InstallBindings()
        {
            Container.BindInstance(_healthBarPrefab).WithId("HealthBar").AsSingle();
        }
    }
}