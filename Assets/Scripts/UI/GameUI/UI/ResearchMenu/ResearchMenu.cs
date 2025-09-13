using UnityEngine;
using System.Collections.Generic;
using Configs;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UI.MVVM;
using Zenject;

namespace Research
{
    public class ResearchMenu : MonoBehaviour
    {
        [Header("Research Menu")]
        [SerializeField] private TextMeshProUGUI _skillPointText;
        
        [Header("Learned Research")] 
        [SerializeField] private CanvasGroup _learnedSkillMenu;
        [SerializeField] private TextMeshProUGUI _nameSkillMenu;
        [SerializeField] private TextMeshProUGUI _descriptionSkillMenu;
        [SerializeField] private TextMeshProUGUI _nideSkillPontText;
        [SerializeField] private Button _learningBtn;

        private void Awake()
        {
            setTextSkillPoint();
            
            SkillPlayerPrefs.ApdateSkillPoint += setTextSkillPoint;
            ResearchButton.ResearcDelegate += OpenLearnedSkillMenu;
            
            _learnedSkillMenu.GetComponent<Button>().onClick.AddListener(CloseLearnedSkillMenu);
            _learnedSkillMenu.alpha = 0;
            _learnedSkillMenu.gameObject.SetActive(false);
        }

        private void setTextSkillPoint() =>
            _skillPointText.text = SkillPlayerPrefs.GetSkillPoints().ToString();

        private void OpenLearnedSkillMenu(ResearchSO _config)
        {

            _nideSkillPontText.text = "Skill Point: " + _config.NideSkillPoint;

            _nameSkillMenu.text = _config.ResearcName;
            _descriptionSkillMenu.text = _config.Description;

            _learningBtn.onClick.RemoveAllListeners();
            _learningBtn.onClick.AddListener(() => TryLearnSkill(_config));

            _learnedSkillMenu.gameObject.SetActive(true);
            _learnedSkillMenu.DOFade(1, 0.7f);
        }

        private void TryLearnSkill(ResearchSO _config)
        {
            if (PlayerPrefs.GetInt(_config.ResearchName.ToString()) <= 0) // (У тебе тут ще опечатка була: ResearchName vs ResearcName)
            {
                if (SkillPlayerPrefs.UseSkillPoint(_config.NideSkillPoint))
                {
                    PlayerPrefs.SetInt(_config.ResearchName.ToString(), 1);
                    PlayerPrefs.Save();
                    
                    SkillPlayerPrefs.InvokeUpdateSkillPoint();

                    if (_config.ResearchName ==  ResearchNames.ResearchLevel_5)
                        GameUILogic.OnGameEnd(true);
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
            _learnedSkillMenu.GetComponent<Button>().onClick.RemoveAllListeners();
            ResearchButton.ResearcDelegate -= OpenLearnedSkillMenu;
        }
    }
}