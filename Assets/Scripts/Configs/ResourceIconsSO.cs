using System.Collections.Generic;
using UI;
using UnityEngine;

[CreateAssetMenu(fileName = "ResourceIconsDatabase", menuName = "Configs/Resource Icons Database")]
public class ResourceIconsSO : ScriptableObject
{
    [System.Serializable]
    public class ResourceIconEntry
    {
        public ResourceType type;
        public Sprite icon;
    }

    [SerializeField] private List<ResourceIconEntry> icons;

    private Dictionary<ResourceType, Sprite> _iconMap;

    public Sprite GetIcon(ResourceType type)
    {
        if (_iconMap == null)
        {
            _iconMap = new Dictionary<ResourceType, Sprite>();
            foreach (var entry in icons)
            {
                if (!_iconMap.ContainsKey(entry.type))
                    _iconMap.Add(entry.type, entry.icon);
            }
        }

        return _iconMap.TryGetValue(type, out var icon) ? icon : null;
    }
}