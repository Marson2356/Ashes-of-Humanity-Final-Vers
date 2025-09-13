using DefaultNamespace;
using Skill;
using UI;

namespace Configs
{
    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(fileName = "SkillSO", menuName = "Configs/SkillSO")]
    public class SkillSO : ScriptableObject
    {
        [Header("Set Element Skill")]
        public Sprite icon;
        public string _skillName;
        [TextArea] public string description;           
        
        [Header("Skill")]
        public NameSkill _nameSkill;
        public int _skillLevel;
        public List<DiscovererSkill> _NideSkills;
        public List<ResourceAmount> requiredResources;  
    }

}