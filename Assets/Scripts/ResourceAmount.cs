using System;
using UI;
using UnityEngine.Serialization;

namespace DefaultNamespace
{
    [Serializable]
    public struct ResourceAmount
    {
        public ResourceType resourceType;
        public int amount;
    }
}