using System.Collections.Generic;
using DefaultNamespace;
using DG.Tweening;
using Skill;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using UnityEngine.EventSystems;

#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Configs;

namespace Skill
{
    public class ButtonSkill : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Config")] [SerializeField] private SkillSO _config;

        [Header("Line")] [SerializeField] private ProgresBar[] Line;
        [SerializeField] private float _durationLine = 0.4f;
        [SerializeField] private bool _nideLine = true;

        [Header("Skill Element")] [SerializeField]
        private Button _learnedSkillButton;

        [SerializeField] private CanvasGroup _isInteractabler;
        [SerializeField] private CanvasGroup _learnedSkill;
        [SerializeField] private TextMeshProUGUI _nameSkillTMP;
        [SerializeField] private Image _iconSkill;
        [SerializeField] private float _duration = 0.5f;

        private bool _pointerEnter = false;

        public delegate void Delegate(SkillSO _config);

        public static Delegate SkillDelegate;

        private void Start()
        {
            ApplyVisuals();
            _learnedSkillButton.onClick.AddListener(() => SkillDelegate?.Invoke(_config));

            SkillPlayerPrefs.ApdateSkill += CheckSkill;
            CheckSkill();
        }


        private void ApplyVisuals()
        {
            if (_iconSkill != null && _config.icon != null) _iconSkill.sprite = _config.icon;
            if (_nameSkillTMP != null && _config._skillName != null) _nameSkillTMP.text = _config._skillName;
        }

        // ЦЕ ВАЖЛИВО — викликається в редакторі коли змінюєш поле в інспекторі
        private void OnValidate()
        {
            ApplyVisuals();

            // Якщо хочеш щоб зміни одразу бачилися у редакторі
#if UNITY_EDITOR
            if (!Application.isPlaying)
                EditorUtility.SetDirty(this);
#endif
        }

        private void OnDestroy() =>
            _learnedSkillButton.onClick.RemoveAllListeners();

        private void CheckSkill()
        {
            if (_config._skillLevel == 1 && _nideLine == false)
            {
                _isInteractabler.alpha = 0;
                _isInteractabler.gameObject.SetActive(false);
            }
            else if (DiscovererSkills())
            {
                _isInteractabler.DOFade(0, _duration)
                    .OnComplete(() => _isInteractabler.gameObject.SetActive(false));

                if (_nideLine)
                    for (int i = 0; i < Line.Length; i++)
                        if (Line[i].writeProgress == false)
                            Line[i].Progresing(_durationLine);

            }
            else
            {
                if (_isInteractabler.alpha == 0)
                    _isInteractabler.alpha = 1;

                _isInteractabler.gameObject.SetActive(true);
            }

            if (SkillPlayerPrefs.GetSkill(_config._nameSkill) >= _config._skillLevel)
            {
                _learnedSkill.gameObject.SetActive(true);
                _learnedSkill.DOFade(1, _duration);
            }
            else
            {
                _learnedSkill.gameObject.SetActive(false);

                if (_learnedSkill.alpha == 1)
                    _learnedSkill.alpha = 0;
            }
        }

        private bool DiscovererSkills()
        {
            bool[] AlldiscovererSkill = new bool[_config._NideSkills.Count];


            for (int i = 0; i < _config._NideSkills.Count; i++)
            {
                if (_config._NideSkills[i]._discovererSkillLevel <=
                    SkillPlayerPrefs.GetSkill(_config._NideSkills[i]._discovererNameSkill))
                    AlldiscovererSkill[i] = true;
                else
                    AlldiscovererSkill[i] = false;
            }

            foreach (var skill in AlldiscovererSkill)
                if (skill == false)
                    return false;

            return true;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_nideLine)
                for (int i = 0; i < Line.Length; i++)
                    if (Line[i].writeProgress == false)
                        Line[i].ShowNideProgres();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_nideLine)
                for (int i = 0; i < Line.Length; i++)
                    if (Line[i].writeProgress == false)
                        Line[i].StopShowNideProgres();
        }
    }
}
