using GameLogic;
using UnityEngine;
using System.Collections;
using Configs;
using DG.Tweening;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StructuresUI : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    [Header("UI Button Elements")]
    [SerializeField] private Image _imageBuilding;
    [SerializeField] private TextMeshProUGUI _nameBuilding;
    
    [Header("UI Description Elements")]
    [SerializeField] private GameObject _description;
    [SerializeField] private GameObject _isInteracteble;
    [SerializeField] private TextMeshProUGUI _DescriptionBuilding;
    [SerializeField] private TextMeshProUGUI _CostBuilding;
    
    [Header("Turret Extra Info (optional)")]
    [SerializeField] private GameObject _turretInfoContainer;
    [SerializeField] private TextMeshProUGUI _rangeText;
    [SerializeField] private TextMeshProUGUI _damageText;
    [SerializeField] private TextMeshProUGUI _fireRateText;
    
    private StructuresSO selectedStructreConfig;

    public void Start()
    {
        SetBuild();
        SkillPlayerPrefs.ApdateSkill += SetBuild;
    }

    private void OnDestroy()
    {
        gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
        SkillPlayerPrefs.ApdateSkill -= SetBuild;
    }

    public void SetBuildingUI(StructuresSO structures)
    {
        selectedStructreConfig = structures;

        _imageBuilding.sprite = selectedStructreConfig.sprite;
        _nameBuilding.text = selectedStructreConfig.structureName;
        _DescriptionBuilding.text = selectedStructreConfig.description;
        SetCostTextUI();

        if (selectedStructreConfig is TurretSO turret && _turretInfoContainer != null)
        {
            _turretInfoContainer.SetActive(true);
            _rangeText.text = $"Range: {turret.Range}";
            _damageText.text = $"Damage: {turret.Damage}";
            _fireRateText.text = $"FireRate: {turret.FireRate}";
        }
        else if (_turretInfoContainer != null)
        {
            _turretInfoContainer.SetActive(false);
        }

        gameObject.GetComponent<Button>()
            .onClick.AddListener(() => BuildStructure(structures));
    }

    private void SetCostTextUI()
    {
        string text = "";
        for (int i = 0; i < selectedStructreConfig.cost.Count; i++)
        {
            text += $"{selectedStructreConfig.cost[i].resourceType} {selectedStructreConfig.cost[i].amount}";
            if (i != selectedStructreConfig.cost.Count - 1)
                text += ", ";
            else
                text += ".";
        }
        _CostBuilding.text = text;
    }

    private void BuildStructure(StructuresSO structure)
    {
        StructurePlacement.Instance.ChooseStructure(structure);
    }

    private void SetBuild()
    {
        if (selectedStructreConfig.nideSkills._discovererSkillLevel <= SkillPlayerPrefs.GetSkill(selectedStructreConfig.nideSkills._discovererNameSkill) &&
            selectedStructreConfig.nideSkills._discovererNameSkill != null)
        {
            _isInteracteble.gameObject.SetActive(false);
            this.GetComponent<Button>().interactable = true;
        }
        else
        {
            _isInteracteble.gameObject.SetActive(true);
            this.GetComponent<Button>().interactable = false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StartCoroutine(FadeDescription(true, 0.2f));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartCoroutine(FadeDescription(false, 0.1f));
    }

    private IEnumerator FadeDescription(bool fadeIn, float duration)
    {
        if (fadeIn)
        {
            _description.SetActive(true);
            _description.GetComponent<CanvasGroup>().DOFade(1f, duration);
            yield return null;
        }
        else
        {
            _description.GetComponent<CanvasGroup>().DOFade(0f, 0.3f);
            yield return new WaitForSeconds(duration);
            _description.SetActive(false);
        }
    }
}
