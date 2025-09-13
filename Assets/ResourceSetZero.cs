using System;
using UI;
using UI.MVVM;
using UnityEngine;
using Zenject;

public class ResourceSetZero : MonoBehaviour
{
    [Inject] private ResourceViewModel _viewModel;

    private void SetZero()
    {
        foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
        {
            _viewModel.Add(type, 0);
        }
    }

    private void Start()
    {
        SetZero();
    }
}