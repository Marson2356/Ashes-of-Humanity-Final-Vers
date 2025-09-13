using System.Collections.Generic;
using UnityEngine;

public enum ResearchNames
{
    ResearchLevel_1,

    ResearchLevel_2_1,
    ResearchLevel_2_2,
    ResearchLevel_2_3,

    ResearchLevel_3,

    ResearchLevel_4_1,
    ResearchLevel_4_2,
    ResearchLevel_4_3,
    ResearchLevel_4_4,

    ResearchLevel_5,
}

namespace Research
{
    [CreateAssetMenu(fileName = "ResearchSO", menuName = "Configs/ResearchSO")]
    public class ResearchSO : ScriptableObject
    {
        [Header("Set Element Resourch")] public Sprite Icon;
        public string ResearcName;
        [TextArea] public string Description;

        [Header("Resourch")] 
        public int NideSkillPoint;
        public ResearchNames ResearchName;
        public List<ResearchNames> NideResearch;
    }
}
