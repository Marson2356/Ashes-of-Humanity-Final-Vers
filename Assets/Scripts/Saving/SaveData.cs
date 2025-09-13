using System;
using System.Collections.Generic;
using DefaultNamespace;
using DefaultNamespace.Saving;
using UnityEngine;

[Serializable]
public class SaveData
{
    public List<StructureData> structures = new List<StructureData>();
    public List<ResourceAmount> resources = new List<ResourceAmount>();
}
