using System;
using System.Collections.Generic;
using DefaultNamespace;

namespace UI.MVVM
{
    public class ResourceViewModel
    {
        private ResourceModel _model;

        public Dictionary<ResourceType, int> ResourceCache = new();

        public event Action<ResourceType, int> OnResourceChanged;

        public ResourceViewModel(ResourceModel model)
        {
            _model = model;

            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                ResourceCache[type] = _model.Get(type);
            }

            _model.OnResourceChanged += (type, value) =>
            {
                ResourceCache[type] = value;
                OnResourceChanged?.Invoke(type, value);
            };
        }

        public void SaveResources()
        {
            Bootstrapper.Instance.CurrentSaveData.resources.Clear();
            foreach (var resource in ResourceCache)
            {
                Bootstrapper.Instance.CurrentSaveData.resources.Add(new ResourceAmount()
                {
                    resourceType = resource.Key,
                    amount = resource.Value
                });
            }
        }

        public int Get(ResourceType type) => ResourceCache[type];

        public void Add(ResourceType type, int value)
        {
            _model.Add(type, value);
        }

        public void Substract(ResourceType type, int value)
        {
            _model.Substract(type, value);
        }

        public void ClearResources()
        {
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                ResourceCache[type] = 0;
                OnResourceChanged?.Invoke(type, 0);
            }
        }
    }
}