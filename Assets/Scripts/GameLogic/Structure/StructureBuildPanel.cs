using System;
using System.Collections.Generic;
using System.Net.Mime;
using Configs;
using GameLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StructureBuildPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _descriptionTitle;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private Image _descriptionIcon;
    [SerializeField] private List<TextMeshProUGUI> _resourceTexts;
    [SerializeField] private Button _buildButton;

    public StructuresSO selectedStructreConfig { get; private set; }

    private void Start()
    {
        _buildButton.onClick.AddListener(BuildStructure);
    }

    public void SetStructure(StructuresSO config)
    {
        selectedStructreConfig = config;

        _descriptionTitle.text = config.name;
        _descriptionText.text = config.description;
        _descriptionIcon.sprite = config.sprite;

        for (int i = 0; i < _resourceTexts.Count; i++)
        {
            if (i < config.cost.Count)
            {
                var res = config.cost[i];
                _resourceTexts[i].text = $"{res.resourceType}: {res.amount}";
            }
            else
            {
                _resourceTexts[i].text = "";
            }
        }
    }

    private void BuildStructure()
    {
        if (selectedStructreConfig != null)
        {
            Bootstrapper.Instance.OnClick();
            StructurePlacement.Instance.ChooseStructure(selectedStructreConfig);
        }
    }
}
