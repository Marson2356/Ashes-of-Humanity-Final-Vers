using Configs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameLogic
{
    public class StructureItem : MonoBehaviour
    {
        [SerializeField] private StructuresSO _config;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private Image _icon;
        [SerializeField] private Button _structurePanelButton;
        [SerializeField] private StructureBuildPanel _buildPanel;

        private void Awake()
        {
            _nameText.text = _config.name;
            _icon.sprite = _config.sprite;
           
        }

        private void Start()
        { 
            _structurePanelButton.onClick.AddListener(SelectStructure);
        }

        private void OnDestroy()
        {
            _structurePanelButton.onClick.RemoveListener(SelectStructure);
        }

        private void SelectStructure()
        {
            _buildPanel.SetStructure(_config);
        }

    }
}