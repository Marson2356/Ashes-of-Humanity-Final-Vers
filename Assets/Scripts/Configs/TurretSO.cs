using System.Collections.Generic;
using Ami.BroAudio;
using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "New Turret", menuName = "Configs/Turret")]
    public class TurretSO : StructuresSO
    {
        [Header("Turret info")]
        public float Range = 5f;
        public float FireRate = 1f;
        public int Damage = 1;
        public bool CanFireBurst = false; 
        public int BurstCount = 3; 
        public float BurstDelay = 0.1f;
        public bool HasSpread = false;
        public SoundID turretSound;
    }
}