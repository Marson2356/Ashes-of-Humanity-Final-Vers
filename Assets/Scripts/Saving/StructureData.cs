using System;

namespace DefaultNamespace.Saving
{
    [Serializable]
    public class StructureData
    {
        public string id;
        public string structureName;
        public float posX, posY, posZ;
        public float rotY;
    }
}