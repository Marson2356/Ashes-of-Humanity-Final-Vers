using System;
using System.Collections.Generic;
using Configs;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UI.MVVM;
using Zenject;
using ResourceAmount = DefaultNamespace.ResourceAmount;

namespace Skill
{
    public class SkillMenuUILogic : MonoBehaviour
    {
        [Inject] private ResourceViewModel _resourceViewModel;

        [Header("Skill Menus")] [SerializeField]
        private GameObject skillShield;

        [SerializeField] private GameObject skillWeapon;
        [SerializeField] private GameObject skillPeople;
        [SerializeField] private GameObject skillResources;

        [Header("Buttons")] [SerializeField] private Button btn_skillShield;
        [SerializeField] private Button btn_skillWeapon;
        [SerializeField] private Button btn_skillPeople;
        [SerializeField] private Button btn_skillResources;

        [Header("Learned Skill UI")] [SerializeField]
        private CanvasGroup _learnedSkillMenu;

        [SerializeField] private TextMeshProUGUI _nameSkillMenu;
        [SerializeField] private TextMeshProUGUI _descriptionSkillMenu;
        [SerializeField] private TextMeshProUGUI _resourcesSkillMenu;
        [SerializeField] private Button _learningBtn;

        private List<Button> BtnList = new();
        private List<GameObject> skillMenuList = new();

        private void Awake()
        {
            BtnList.Add(btn_skillShield);
            BtnList.Add(btn_skillWeapon);
            BtnList.Add(btn_skillPeople);
            BtnList.Add(btn_skillResources);

            skillMenuList.Add(skillShield);
            skillMenuList.Add(skillWeapon);
            skillMenuList.Add(skillPeople);
            skillMenuList.Add(skillResources);

            btn_skillShield.onClick.AddListener(() => OnSetSkillMenu(btn_skillShield, skillShield));
            btn_skillResources.onClick.AddListener(() => OnSetSkillMenu(btn_skillResources, skillResources));
            btn_skillPeople.onClick.AddListener(() => OnSetSkillMenu(btn_skillPeople, skillPeople));
            btn_skillWeapon.onClick.AddListener(() => OnSetSkillMenu(btn_skillWeapon, skillWeapon));

            OnSetSkillMenu(btn_skillShield, skillShield);

            ButtonSkill.SkillDelegate += OpenLearnedSkillMenu;

            _learnedSkillMenu.GetComponent<Button>().onClick.AddListener(CloseLearnedSkillMenu);
            _learnedSkillMenu.alpha = 0;
            _learnedSkillMenu.gameObject.SetActive(false);
        }

        private void OnSetSkillMenu(Button buttonThis, GameObject skillMenuSet)
        {
            foreach (var skillMenu in skillMenuList)
                skillMenu.SetActive(skillMenu == skillMenuSet);

            foreach (var btn in BtnList)
                btn.interactable = btn != buttonThis;
        }

        private void OpenLearnedSkillMenu(SkillSO _config)
        {
            string resText = "";
            foreach (var res in _config.requiredResources)
                resText += $"{res.resourceType} {res.amount}, ";
            _resourcesSkillMenu.text = resText.TrimEnd(',', ' ');

            _nameSkillMenu.text = _config._skillName;
            _descriptionSkillMenu.text = _config.description;

            _learningBtn.onClick.RemoveAllListeners();
            _learningBtn.onClick.AddListener(() => TryLearnSkill(_config));

            _learnedSkillMenu.gameObject.SetActive(true);
            _learnedSkillMenu.DOFade(1, 0.7f);
        }

        private void TryLearnSkill(SkillSO _config)
        {
            if (_config._skillLevel > SkillPlayerPrefs.GetSkill(_config._nameSkill))
            {
                bool canLearn = true;

                foreach (var res in _config.requiredResources)
                {
                    if (_resourceViewModel.Get(res.resourceType) < res.amount)
                    {
                        canLearn = false;
                        break;
                    }
                }

                if (canLearn)
                {
                    foreach (var res in _config.requiredResources)
                        _resourceViewModel.Substract(res.resourceType, res.amount);

                    SkillPlayerPrefs.SetSkill(_config._nameSkill, _config._skillLevel);
                }
                else
                {
                    Debug.Log("Не вистачає ресурсів для прокачки!");
                }
            }

            CloseLearnedSkillMenu();
        }

        private void CloseLearnedSkillMenu()
        {
            _learnedSkillMenu.DOFade(0, 0.5f)
                .OnComplete(() => _learnedSkillMenu.gameObject.SetActive(false));
        }

        private void OnDestroy()
        {
            BtnList.Clear();
            skillMenuList.Clear();

            btn_skillShield.onClick.RemoveAllListeners();
            btn_skillResources.onClick.RemoveAllListeners();
            btn_skillPeople.onClick.RemoveAllListeners();
            btn_skillWeapon.onClick.RemoveAllListeners();

            _learnedSkillMenu.GetComponent<Button>().onClick.RemoveAllListeners();

            ButtonSkill.SkillDelegate -= OpenLearnedSkillMenu;
        }
    }
}
