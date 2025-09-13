using System.Collections.Generic;
using DefaultNamespace;
using GameLogic;
using Skill;
using UnityEngine;

namespace Configs
{
    [CreateAssetMenu(fileName = "New Structure", menuName = "Configs/Structure")]
    public class StructuresSO : ScriptableObject
    {
        [Header("Basic Info")]
        public string structureName;
        public string description;
        public GameObject prefab;
        public int health;
        public Sprite sprite;
        public int MaxWorkers;
        public int priority;

        [Header("Generation Settings")]
        public bool isGenerativeStructure = false;
        public float generationInterval;

        [Header("Cost & Production")]
        public List<ResourceAmount> cost;
        public List<StructureOutputStructure> outputResources;
        public List<StructureInputStruct> inputResources;
        
        [SerializeField] public DiscovererSkill nideSkills;
    }
}