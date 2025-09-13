using System;
using Skill;
using UnityEngine;


namespace Skill
{
    public enum ShildSkillName
    {
        MaxHealth,
        Size,
        RegenRate,
        Damage,
    }

    public class SkillMeneger : MonoBehaviour
    {
        [Header("Shield Skills")] [SerializeField]
        private int[] MaxHealthShield;

        [SerializeField] private float[] SizeShield;
        [SerializeField] private float[] CountdownShield;
        [SerializeField] private float[] DamegeShield;

        [Header("Resorces level")] [SerializeField]
        private float[] Metal;

        [SerializeField] private float[] Energy;
        [SerializeField] private float[] Food;
        [SerializeField] private float[] Wood;
        [SerializeField] private float[] Coal;

        public delegate void Delegate(float number, ShildSkillName skill);

        public static Delegate ShieldSkillDelegate;

        private void Start()
        {
            SkillPlayerPrefs.ApdateSkill += CheckLevelShield;
            CheckLevelShield();
        }

        private void CheckLevelShield()
        {
            int shieldLevel = SkillPlayerPrefs.GetSkill(NameSkill.LevelShield);
            if (shieldLevel > 0 && shieldLevel <= MaxHealthShield.Length)
            {
                if (MaxHealthShield[shieldLevel - 1] > EnergyShield.GetMaxHealth())
                    ShieldSkillDelegate(MaxHealthShield[shieldLevel - 1], ShildSkillName.MaxHealth);
            }

            int sizeLevel = SkillPlayerPrefs.GetSkill(NameSkill.SizeShield);
            if (sizeLevel > 0 && sizeLevel <= SizeShield.Length)
            {
                if (SizeShield[sizeLevel - 1] > EnergyShield.GetSize())
                    ShieldSkillDelegate(SizeShield[sizeLevel - 1], ShildSkillName.Size);
            }

            int countdownLevel = SkillPlayerPrefs.GetSkill(NameSkill.CountdownShield);
            if (countdownLevel > 0 && countdownLevel <= CountdownShield.Length)
            {
                if (CountdownShield[countdownLevel - 1] > EnergyShield.GetRegenRate())
                    ShieldSkillDelegate(CountdownShield[countdownLevel - 1], ShildSkillName.RegenRate);
            }

            /* int damageLevel = SkillPlayerPrefs.GetSkill(NameSkill.DamageShield);
             if (damageLevel > 0 && damageLevel <= DamegeShield.Length)
             {

             }*/
        }
    }
}
