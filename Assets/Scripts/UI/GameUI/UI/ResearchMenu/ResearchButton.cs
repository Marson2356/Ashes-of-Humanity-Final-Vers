
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

#if UNITY_EDITOR
using UnityEditor;
#endif
using Configs;

namespace Research
{
    public class ResearchButton : MonoBehaviour , IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private ResearchSO _config;
        
        [Header("Line")]
        [SerializeField] private ProgresBar[] Line;
        [SerializeField] private float _durationLine = 0.4f; 
        [SerializeField] private bool _nideLine = true;
        
        [Header("Skill Element")]
        [SerializeField] private Button _ResearchButton;
        [SerializeField] private CanvasGroup _isInteractabler;
        [SerializeField] private CanvasGroup _learnedSkill;
        [SerializeField] private TextMeshProUGUI _nameSkillTMP;
        [SerializeField] private Image _iconSkill;
        [SerializeField] private float _duration = 0.5f;
    
        private bool _pointerEnter = false;
        
        public delegate void Delegate(ResearchSO _config);
        public static Delegate ResearcDelegate;

        private void Start()
        {
            ApplyVisuals();
            _ResearchButton.onClick.AddListener(() => ResearcDelegate?.Invoke(_config));
            
            SkillPlayerPrefs.ApdateSkillPoint += CheckResearch;
            CheckResearch();
        }
        
       
        private void ApplyVisuals()
        {
            if (_iconSkill != null &&  _config.Icon != null) _iconSkill.sprite = _config.Icon;
            if (_nameSkillTMP != null && _config.ResearcName != null) _nameSkillTMP.text = _config.ResearcName;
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
            _ResearchButton.onClick.RemoveAllListeners();
        
        private void CheckResearch()
        {
            if (_config.NideResearch == null || _config.NideResearch.Count == 0)
            {
                _isInteractabler.alpha = 0;
                _isInteractabler.gameObject.SetActive(false);
            }
            else if (DiscovererSkills())
            {
                _isInteractabler.DOFade(0,_duration)
                    .OnComplete(() => _isInteractabler.gameObject.SetActive(false));
                
                 if (_nideLine) 
                     for(int i = 0 ; i < Line.Length; i++)
                         if( Line[i].writeProgress == false) 
                             Line[i].Progresing(_durationLine);
                            
            }
            else
            {
                if(_isInteractabler.alpha == 0)
                    _isInteractabler.alpha = 1;
                
                _isInteractabler.gameObject.SetActive(true);
            }

            if(PlayerPrefs.GetInt(_config.ResearchName.ToString()) == 1)
            {
                _learnedSkill.gameObject.SetActive(true);
                _learnedSkill.DOFade(1, _duration);
            }
            else
            {
                _learnedSkill.gameObject.SetActive(false);
                
                if( _learnedSkill.alpha >= 1)
                    _learnedSkill.alpha = 0;
            }
        }

        private bool DiscovererSkills()
        {
            bool[] AlldiscovererSkill = new bool[_config.NideResearch.Count];
            
            for (int i = 0; i < _config.NideResearch.Count; i++)
            { 
                Debug.Log(_config.NideResearch[i].ToString());
                
                if(PlayerPrefs.GetInt(_config.NideResearch[i].ToString(), 0) >= 1) 
                    AlldiscovererSkill[i] = true;
                else
                    AlldiscovererSkill[i] = false;
            }
    
            foreach (var skill in AlldiscovererSkill)
                if(skill == false)
                    return false;
        
            return true;
        }
        
        public void  OnPointerEnter(PointerEventData eventData)
        {
            if(_nideLine)
                 for(int i = 0 ; i < Line.Length; i++)
                     if( Line[i].writeProgress == false)
                        Line[i].ShowNideProgres();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if(_nideLine) 
                for(int i = 0 ; i < Line.Length; i++)
                    if( Line[i].writeProgress == false) 
                        Line[i].StopShowNideProgres();
        }
    }
}
