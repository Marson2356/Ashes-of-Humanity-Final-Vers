using System;
using UnityEngine;

namespace GameSistem
{
    public class Events : MonoBehaviour
    {
        public static event Action _buildMod;

        public static void BuildMode() =>
            _buildMod?.Invoke();
    }
}

