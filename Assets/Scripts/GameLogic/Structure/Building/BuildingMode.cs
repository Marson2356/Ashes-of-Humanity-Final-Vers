using UnityEngine;

namespace Scripts
{
    public class BuildingMode: MonoBehaviour
    {
        [SerializeField] private DrawVisualGrid _drawVisualGrid;
        private bool _isBuildingMode = false;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.B))
            {
                _isBuildingMode = !_isBuildingMode;
                _drawVisualGrid.SetGridVisible(_isBuildingMode);
                GameSistem.Events.BuildMode();
            }
        }
    
    }
}