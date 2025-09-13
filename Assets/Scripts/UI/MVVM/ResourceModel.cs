using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI.MVVM
{
    public class ResourceModel
    {
        private Dictionary<ResourceType, int> _resources = new();
        public event Action<ResourceType, int> OnResourceChanged;

        public int Get(ResourceType type) => _resources.TryGetValue(type, out var value) ? value : 0;

        public void Set(ResourceType type, int value)
        {
            _resources[type] = value;
            OnResourceChanged?.Invoke(type, value);
        }

        public void Add(ResourceType type, int amount)
        {
            if (!_resources.ContainsKey(type))
                _resources[type] = 0;

            _resources[type] += amount;
            OnResourceChanged?.Invoke(type, _resources[type]);
        }

        public void Substract(ResourceType type, int amount)
        {
            if (_resources.TryGetValue(type, out int val))
                _resources[type] = Mathf.Max(0, val - amount);
            OnResourceChanged?.Invoke(type, _resources[type]);
        }
    }
}