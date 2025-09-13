using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace UI.MVVM
{
    public class ResourceView : MonoBehaviour
    {
        [Inject] private ResourceViewModel _vm;

        [SerializeField] private ResourceIconsSO iconsDatabase;

        [SerializeField] private Transform firstResourcePanel;
        [SerializeField] private Transform secondResourcePanel;
        [SerializeField] private ResourceItemView _resourceItemPrefab;
        [SerializeField] private ResourceItemView _secondResourceItemView;
        [SerializeField] private int devideItemsInPanelBy = 2;

        private Dictionary<ResourceType, ResourceItemView> _items = new();
        private Dictionary<ResourceType, ResourceStats> _resourceStats = new();

        private class ResourceStats
        {
            public int LastValue;
            public Queue<(float time, int value)> history = new Queue<(float, int)>();
        }

        private void Start()
        {
            if (secondResourcePanel)
            {
                int i = 0;
                foreach (var resource in _vm.ResourceCache)
                {
                    if (i % devideItemsInPanelBy == 0)
                    {
                        var item = Instantiate(_resourceItemPrefab, firstResourcePanel);
                        item.UpdateText(resource.Value, resource.Key, iconsDatabase.GetIcon(resource.Key));
                        _items.Add(resource.Key, item);
                    }
                    else
                    {
                        var item = Instantiate(_secondResourceItemView, secondResourcePanel);
                        item.UpdateText(resource.Value, resource.Key, iconsDatabase.GetIcon(resource.Key));
                        _items.Add(resource.Key, item);
                    }

                    i++;
                }
            }
            else
            {
                foreach (var resource in _vm.ResourceCache)
                {
                    var item = Instantiate(_resourceItemPrefab, firstResourcePanel);
                    item.UpdateText(resource.Value, resource.Key, iconsDatabase.GetIcon(resource.Key));
                    _items.Add(resource.Key, item);
                }
            }

            _vm.OnResourceChanged += OnResourceChanged;
        }

        private void OnResourceChanged(ResourceType type, int value)
        {
            if (!_items.TryGetValue(type, out var item)) return;

            if (!_resourceStats.ContainsKey(type))
                _resourceStats[type] = new ResourceStats { LastValue = value };

            var stats = _resourceStats[type];

            stats.history.Enqueue((Time.time, value));
            stats.LastValue = value;

            while (stats.history.Count > 0 && Time.time - stats.history.Peek().time > 10f)
                stats.history.Dequeue();

            float perMinute = 0f;
            if (stats.history.Count >= 2)
            {
                var first = stats.history.Peek();
                var last = (Time.time, value);

                float deltaValue = last.value - first.value;
                float deltaTime = last.time - first.time;

                perMinute = (deltaValue / deltaTime) * 60f;
            }

            Sprite icon = iconsDatabase.GetIcon(type);

            item.UpdateText(value, type, icon, perMinute);
        }

    }
}
