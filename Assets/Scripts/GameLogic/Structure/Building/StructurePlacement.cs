using System;
using System.Collections.Generic;
using System.Linq;
using Configs;
using DefaultNamespace;
using DefaultNamespace.Saving;
using UI.MVVM;
using UnityEngine;
using Zenject;

namespace GameLogic
{
    public class StructurePlacement : MonoBehaviour
    {
        private StructuresSO _selectedStructureConfig;

        [SerializeField] private LayerMask _placeableLayer;
        [Inject] private ResourceViewModel _viewModel;
        [Inject] private DiContainer _container;

        private bool _pendingCancel;
        private bool _isDeleting = false;

        public static StructurePlacement Instance;

        private Vector3 _lastValidPosition = Vector3.zero;
        private GameObject _structurePreview;
        public List<Vector3> _structuresPositions = new List<Vector3>();
        private List<GameObject> _placedStructures = new List<GameObject>();
        private bool _isBuilding;
        private float _currentRotationY = 0f;
        private List<StructuresSO> _allStructureConfigs;
        private GameObject _rangeIndicator;

        public List<Vector3> GetStructuresPositions() => _structuresPositions;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            _allStructureConfigs = Resources.LoadAll<StructuresSO>("Configs/StructuresUI").ToList();
        }

        private void Update()
        {
            if (_pendingCancel)
            {
                _pendingCancel = false;
                return;
            }

            if (Input.GetKeyDown(KeyCode.B))
                HandlePlacement();

            if (_isBuilding)
            {
                UpdatePreviewPosition();
                RotateStructure();

                if (Input.GetMouseButtonDown(0))
                    PlaceStructure();
                if (Input.GetKeyDown(KeyCode.Escape))
                    CancelPlacement();
            }

            if (_isDeleting && Input.GetMouseButtonDown(0))
            {
                TryDeleteStructure();
            }
        }

        public void EnableDeleteMode()
        {
            _isDeleting = true;
            CancelPlacement(); 
            Debug.Log("Delete mode enabled. Click on a structure to remove it.");
        }

        private void TryDeleteStructure()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                var structure = hit.collider.GetComponentInParent<Structure>();
                if (structure != null)
                {
                    if (structure.GetComponent<TowerManager>() != null)
                    {
                        Debug.Log("Вежу не можна видаляти!");
                        return;
                    }


                    DestroyStructure(structure.gameObject);
                    _isDeleting = false; 
                    Debug.Log($"Structure {structure.Id} destroyed.");
                }
            }
        }


        public void DestroyStructure(GameObject structure)
        {
            if (structure == null) return;

            _placedStructures.Remove(structure);
            _structuresPositions.Remove(structure.transform.position);

            var structureComp = structure.GetComponent<Structure>();
            if (structureComp != null && Bootstrapper.Instance != null && Bootstrapper.Instance.CurrentSaveData != null)
            {
                var structureData = Bootstrapper.Instance.CurrentSaveData.structures
                    .FirstOrDefault(s => s.id == structureComp.Id);
                if (structureData != null)
                    Bootstrapper.Instance.CurrentSaveData.structures.Remove(structureData);
            }

            Destroy(structure);
        }

        private void PlaceStructure()
        {
            
            if (!_isBuilding || _structurePreview == null) return;

            if (_selectedStructureConfig == null)
            {
                Debug.LogError("[StructurePlacement] Selected config is NULL.");
                CancelPlacement();
                return;
            }

            if (_selectedStructureConfig.prefab == null)
            {
                Debug.LogError($"[StructurePlacement] Prefab is NULL for {_selectedStructureConfig.structureName}");
                CancelPlacement();
                return;
            }

            Vector3 position = _structurePreview.transform.position;
            IsCollidingCheck collidingCheck = _structurePreview.GetComponent<IsCollidingCheck>();

            if (collidingCheck == null)
            {
                Debug.LogError("[StructurePlacement] IsCollidingCheck is missing on preview!");
                return;
            }
            Debug.Log($"Trying to place at {position}, Colliding: {collidingCheck.IsPlaceable()}, Occupied: {IsOccupied(position)}");

            if (!IsOccupied(position) && collidingCheck.IsPlaceable())
            {
                if (!ResourceCheck())
                    return;

                GameObject structure = _container != null
                    ? _container.InstantiatePrefab(_selectedStructureConfig.prefab, position,
                        _structurePreview.transform.rotation, null)
                    : Instantiate(_selectedStructureConfig.prefab, position, _structurePreview.transform.rotation);

                if (structure == null)
                {
                    Debug.LogError("[StructurePlacement] Failed to instantiate structure prefab.");
                    CancelPlacement();
                    return;
                }

                foreach (var comp in structure.GetComponentsInChildren<MonoBehaviour>())
                    comp.enabled = true;

                foreach (var collider in structure.GetComponentsInChildren<Collider>())
                    collider.isTrigger = false;

                var structureComp = structure.GetComponent<Structure>() ?? structure.AddComponent<Structure>();
                var id = Guid.NewGuid().ToString();
                structureComp.Init(_selectedStructureConfig, id);

                _structuresPositions.Add(position);
                _placedStructures.Add(structure);

                if (_selectedStructureConfig is TurretSO turretConfig)
                {
                    var turret = structure.GetComponent<GameLogic.Turret.Turret>() ??
                                 structure.GetComponentInChildren<GameLogic.Turret.Turret>(true);
                    turret?.Init(turretConfig);
                }

                if (Bootstrapper.Instance?.CurrentSaveData != null)
                {
                    StructureData structureData = new StructureData
                    {
                        id = id,
                        structureName = _selectedStructureConfig.structureName,
                        posX = position.x,
                        posY = position.y,
                        posZ = position.z,
                        rotY = structure.transform.rotation.eulerAngles.y
                    };
                    Bootstrapper.Instance.CurrentSaveData.structures.Add(structureData);
                    Bootstrapper.Instance.OnStructurePlacement();
                }

                CancelPlacement();
                _pendingCancel = true;
            }
        }

        public void LoadStructuresFromSave()
        {
            if (Bootstrapper.Instance?.CurrentSaveData == null) return;

            foreach (var structureData in Bootstrapper.Instance.CurrentSaveData.structures)
            {
                var structureConfig = _allStructureConfigs.FirstOrDefault(c => c.structureName == structureData.structureName);
                if (structureConfig == null) continue;

                var position = new Vector3(structureData.posX, structureData.posY, structureData.posZ);
                var rotation = Quaternion.Euler(0, structureData.rotY, 0);

                GameObject structure = _container != null
                    ? _container.InstantiatePrefab(structureConfig.prefab, position, rotation, null)
                    : Instantiate(structureConfig.prefab, position, rotation);

                if (structure == null) continue;

                foreach (var comp in structure.GetComponentsInChildren<MonoBehaviour>())
                    comp.enabled = true;

                foreach (var collider in structure.GetComponentsInChildren<Collider>())
                    collider.isTrigger = false;

                var structureComp = structure.GetComponent<Structure>() ?? structure.AddComponent<Structure>();
                structureComp.Init(structureConfig, structureData.id);

                if (structureConfig is TurretSO turretConfig)
                {
                    var turret = structure.GetComponent<GameLogic.Turret.Turret>() ??
                                 structure.GetComponentInChildren<GameLogic.Turret.Turret>(true);
                    turret?.Init(turretConfig);
                }

                _structuresPositions.Add(position);
                _placedStructures.Add(structure);
            }
        }
        
        private void CreateRangeIndicator(float range)
        {
            _rangeIndicator = new GameObject("RangeIndicator");
            _rangeIndicator.transform.SetParent(_structurePreview.transform);
            _rangeIndicator.transform.localPosition = Vector3.zero;

            LineRenderer line = _rangeIndicator.AddComponent<LineRenderer>();

            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 100; 
            line.widthMultiplier = 0.5f; 

            line.material = new Material(Shader.Find("Unlit/Color"));
            line.material.color = new Color(0f, 1f, 0f, 0.6f);
    
            line.sortingOrder = 10;


            float angleStep = 360f / line.positionCount;
            for (int i = 0; i < line.positionCount; i++)
            {
                float angle = Mathf.Deg2Rad * i * angleStep;
                float x = Mathf.Cos(angle) * range;
                float z = Mathf.Sin(angle) * range;
                line.SetPosition(i, new Vector3(x, 0.05f, z));
            }
            
            for (int i = 0; i < line.positionCount; i++)
                Debug.DrawLine(_structurePreview.transform.position, line.GetPosition(i) + _structurePreview.transform.position, Color.green, 5f);

        }


        private bool ResourceCheck()
        {
            foreach (ResourceAmount resource in _selectedStructureConfig.cost)
            {
                if (_viewModel.Get(resource.resourceType) < resource.amount)
                {
                    CancelPlacement();
                    return false;
                }
            }

            foreach (ResourceAmount resource in _selectedStructureConfig.cost)
                _viewModel.Substract(resource.resourceType, resource.amount);

            return true;
        }

        private void RotateStructure()
        {
            if (Input.GetKeyDown(KeyCode.R) && _isBuilding)
            {
                _currentRotationY += 90f;
                _structurePreview.transform.rotation = Quaternion.Euler(0, _currentRotationY, 0);
            }
        }

        private void UpdatePreviewPosition()
        {
            if (TryGetMouseWorldPosition(out Vector3 mousePosition))
            {
                Vector3 gridPosition = GetGridPosition(mousePosition);
                _structurePreview.transform.position = gridPosition;
            }
        }

        private void HandlePlacement()
        {
            if (_isBuilding)
                CancelPlacement();
        }

        private bool TryGetMouseWorldPosition(out Vector3 worldPosition)
        {
            worldPosition = Vector3.zero;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _placeableLayer))
            {
                worldPosition = hit.point;
                return true;
            }
            return false;
        }

        private void CancelPlacement()
        {
            _isBuilding = false;
            if (_structurePreview)
                Destroy(_structurePreview);
            _structurePreview = null;
        }

        private bool IsOccupied(Vector3 position) => _structuresPositions.Contains(position);

        public Vector3 GetGridPosition(Vector3 position)
        {
            float x = Mathf.Round(position.x / Scripts.GlobalSettings.CellSize) * Scripts.GlobalSettings.CellSize;
            float z = Mathf.Round(position.z / Scripts.GlobalSettings.CellSize) * Scripts.GlobalSettings.CellSize;
            return new Vector3(x, position.y, z);
        }

        public void ChooseStructure(StructuresSO newStructureConfig)
        {
            _selectedStructureConfig = newStructureConfig;
            StartBuildingStructure();
        }

        private void StartBuildingStructure()
        {
            if (_selectedStructureConfig == null || _selectedStructureConfig.prefab == null) return;

            CancelPlacement();
            _currentRotationY = 0f;

            _structurePreview = Instantiate(_selectedStructureConfig.prefab);
            _structurePreview.name = _selectedStructureConfig.prefab.name + "_Preview";

            foreach (var comp in _structurePreview.GetComponentsInChildren<MonoBehaviour>())
                if (!(comp is StructurePreviewMarker))
                    comp.enabled = false;

            foreach (var collider in _structurePreview.GetComponentsInChildren<Collider>())
                collider.isTrigger = true;

            Rigidbody rb = _structurePreview.GetComponent<Rigidbody>();
            if (rb == null) rb = _structurePreview.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;

            var collidingCheck = _structurePreview.GetComponent<IsCollidingCheck>();
            if (collidingCheck == null)
                collidingCheck = _structurePreview.AddComponent<IsCollidingCheck>();
            collidingCheck.SetGroundLayer(LayerMask.GetMask("Ground"));

            if (_structurePreview.GetComponent<StructurePreviewMarker>() == null)
                _structurePreview.AddComponent<StructurePreviewMarker>();

            _isBuilding = true;
            _structurePreview.transform.rotation = Quaternion.Euler(0, _currentRotationY, 0);

            if (_selectedStructureConfig is TurretSO turretConfig)
                CreateRangeIndicator(turretConfig.Range);
        }




        private void OnEnable()
        {
            if (Bootstrapper.Instance != null)
                Bootstrapper.Instance.OnGameSceneLoaded += HandleGameSceneLoaded;
        }

        private void OnDisable()
        {
            if (Bootstrapper.Instance != null)
                Bootstrapper.Instance.OnGameSceneLoaded -= HandleGameSceneLoaded;
        }

        private void HandleGameSceneLoaded()
        {
            if (Bootstrapper.Instance?.CurrentSaveData?.structures.Count > 0)
                LoadStructuresFromSave();
        }
    }
}

