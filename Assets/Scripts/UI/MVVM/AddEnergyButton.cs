using UI.MVVM;
using UnityEngine;
using Zenject;

public class AddEnergyButton : MonoBehaviour
{
    [Inject] private ResourceViewModel _viewModel;
    public void OnAddEnergyClick()
    {
        _viewModel.Add(UI.ResourceType.Energy, 10);
    }
}
