using System;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

public class GameUILogic : MonoBehaviour
{
    [Header("Game Menu")]
    [SerializeField] private GameObject _gameMenu;
    [SerializeField] private GameObject _BegroundInformation;
    [SerializeField] private GameObject _ButtonContener;
    [SerializeField] private Button[] _ButtonsOnContener;
    [SerializeField] private GameObject _buttonActivePauseMenu;
    [SerializeField] private TextMeshProUGUI _timeGameText;
    [SerializeField] private TextMeshProUGUI _dayCount;
    
    [Header("Game Menu Position Elements")]
    [SerializeField] private int _informationUIPositionYOne;
    [SerializeField] private int _informationUIPositionYTwo;
    [SerializeField] private int _buttonContenerUIPositionYOne;
    [SerializeField] private int _buttonContenerUIPositionYTwo;
    
    [Header("Build Menu")] 
    [SerializeField] private GameObject _prefabBuildMenu;
    [SerializeField] private Button[] _buttonsSetActiveBuildMenu;
    
    private bool _isActiveBuildMenu = false;
    
    [Header("Skill Menu")]
    [SerializeField] private GameObject _prefabSkillMenu;
    [SerializeField] private Button[] _buttonsSetActiveSkillMenu;
    
    private bool _isActiveSkillMenu = false;
    
    [Header("Pause Menu")]
    [SerializeField] private GameObject _prefabPauseMenu;
    [SerializeField] private Button[] _buttonsSetActivePauseMenu;
    [SerializeField] private Button[] _buttonsPauseMenu;
    
    private bool _isActivePauseMenu = false;
    
    [Header("Pause Menu Buttons")]
    [SerializeField] private float _positionXOneButtons;
    [SerializeField] private float _positionXTwoButtons;
    
    [Header("ReseachMenu")]
    [SerializeField] private GameObject _prefabReseachMenu;
    [SerializeField] private Button[] _buttonsSetActiveReseachMenu;
    
    private bool _isActiveReseachMenu = false;
    
    [SerializeField] private GameObject _prefabEndMenu;
    
    [Header("Durations")]
    [SerializeField] float _gameMenuDuration;
    [SerializeField] float _buildMenuDuration;
    [SerializeField] float _skillMenuDuration;
    [SerializeField] float _researchMenuDuration;
    [SerializeField] float _pauseMenuDuration;
    [SerializeField] float _pauseButtonsDuration;
    
    private Sequence _animationSequence;
    
    public static Action<bool> OnGameEnd;
    
    private void Awake()
    {
        ResetUIMenu();

        SetOnClickButtonsMenu();
        
        OnGameEnd += StartEnd;
    }

    private void Start()
    {
        PlayerPrefsControler.OnGameTimeSet += SetGameTime;
        PlayerPrefsControler.OnDayCountSet += SetGameDay;
    }
    
    private void OnDestroy()
    {
        for (int i = 0; i < _buttonsSetActiveBuildMenu.Length; i++)
            _buttonsSetActiveBuildMenu[i].onClick
                .RemoveAllListeners();
        
        for (int i = 0; i < _buttonsSetActiveSkillMenu.Length; i++)
            _buttonsSetActiveSkillMenu[i].onClick
                .RemoveAllListeners();

        for (int i = 0; i < _buttonsSetActivePauseMenu.Length; i++)
            _buttonsSetActivePauseMenu[i].onClick
                .RemoveAllListeners();
        
        PlayerPrefsControler.OnGameTimeSet -= SetGameTime;
        PlayerPrefsControler.OnDayCountSet -= SetGameDay;
        
        OnGameEnd -= StartEnd;
    }
    
    private void SetGameTime() => 
        _timeGameText.text = PlayerPrefsControler.GetGameTime;
    
    private void SetGameDay() =>
        _dayCount.text = "Day:"  + PlayerPrefsControler.GetDayCount;

    private void HideGameMenu()
    {
        HideButtonContenerUI();
        HideGameUpUI();
    }
    private void ShowGameMenu()
    {
        ShowButtonContenerUI();
        ShowGameUpUI();
    }
    
    private IEnumerator SetActiveBuildMod()
    {
        float time = _buildMenuDuration;
        
        if (_isActiveBuildMenu)
        {
            time = time / 2;
            _prefabBuildMenu.GetComponent<CanvasGroup>()
                .DOFade(0, time)
                .OnComplete(()=> _prefabBuildMenu.SetActive(false));
            
            yield return new WaitForSeconds(time);

            ShowButtonContenerUI();
        }
        else
        {
            HideButtonContenerUI();
            
            yield return new WaitForSeconds(_gameMenuDuration);
            
            _prefabBuildMenu.SetActive(true);
            _prefabBuildMenu.GetComponent<CanvasGroup>().DOFade(1, time);
        }
        
        _isActiveBuildMenu = !_isActiveBuildMenu;
    }
    private IEnumerator SetActiveSkilldMod()
    {
        float time = _skillMenuDuration;
        
        if (_isActiveSkillMenu)
        {
            time = time / 2;
            _prefabSkillMenu.GetComponent<CanvasGroup>()
                .DOFade(0, time)
                .OnComplete(()=> _prefabSkillMenu.SetActive(false));
            
            yield return new WaitForSeconds(time);

            ShowGameMenu();
        }
        else
        {
            HideGameMenu();
            
            yield return new WaitForSeconds(_gameMenuDuration);
            
            _prefabSkillMenu.SetActive(true);
            _prefabSkillMenu.GetComponent<CanvasGroup>().DOFade(1, time);
        }
        
        _isActiveSkillMenu = !_isActiveSkillMenu;
    }
    
    private IEnumerator SetActiveResearchMod()
    {
        float time = _researchMenuDuration;
        
        if (_isActiveReseachMenu)
        {
            time = time / 2;
            _prefabReseachMenu.GetComponent<CanvasGroup>()
                .DOFade(0, time)
                .OnComplete(()=> _prefabReseachMenu.SetActive(false));
            
            yield return new WaitForSeconds(time);

            ShowGameMenu();
        }
        else
        {
            HideGameMenu();
            
            yield return new WaitForSeconds(_gameMenuDuration);
            
            _prefabReseachMenu.SetActive(true);
            _prefabReseachMenu.GetComponent<CanvasGroup>().DOFade(1, time);
        }
        
        _isActiveReseachMenu = !_isActiveReseachMenu;
    }
    private IEnumerator SetActivePauseMenu()
    {
        if (_isActivePauseMenu)
        {
            InteractableButtonsOn();
            
            for (int i = 0; i < _buttonsPauseMenu.Length; i++)
            {
                _buttonsPauseMenu[i].GetComponent<RectTransform>()
                    .DOAnchorPos(new(_positionXTwoButtons,_buttonsPauseMenu[i].GetComponent<RectTransform>().anchoredPosition.y), _pauseButtonsDuration).SetEase(Ease.InBack);
                yield return new WaitForSeconds(_pauseButtonsDuration / 2);
            }
            
            _prefabPauseMenu.GetComponent<CanvasGroup>().DOFade(0, _pauseMenuDuration)
                .OnComplete(() => _prefabPauseMenu.SetActive(false));
        }
        else
        {
            InteractableButtonsOff();
            
            _prefabPauseMenu.SetActive(true);
            _prefabPauseMenu.GetComponent<CanvasGroup>().DOFade(1, _pauseMenuDuration);
            
            yield return new WaitForSeconds(_pauseMenuDuration);
            
            for (int i = 0; i < _buttonsPauseMenu.Length; i++)
            {
                _buttonsPauseMenu[i].GetComponent<RectTransform>()
                    .DOAnchorPos(new( _positionXOneButtons,_buttonsPauseMenu[i].GetComponent<RectTransform>().anchoredPosition.y), _pauseButtonsDuration)
                    .SetEase(Ease.OutBack);
                
                yield return new WaitForSeconds(_pauseButtonsDuration / 2);
            }
        }
        
        _isActivePauseMenu = !_isActivePauseMenu;
    }
    
    private void HideGameUpUI()
    {
        Vector2 StartPosition = _BegroundInformation.GetComponent<RectTransform>().anchoredPosition;
        
        _animationSequence = DOTween.Sequence();
        _animationSequence
            .Append(_BegroundInformation.GetComponent<RectTransform>()
                .DOAnchorPos(new Vector2(StartPosition.x, _informationUIPositionYTwo),_gameMenuDuration).SetEase(Ease.InBack))
            .OnComplete(()=> _BegroundInformation.SetActive(false));
    }
    private void ShowGameUpUI()
    {
        Vector2 StartPosition = _BegroundInformation.GetComponent<RectTransform>().anchoredPosition;
        
        _BegroundInformation.SetActive(true);
        
        _animationSequence = DOTween.Sequence();
        _animationSequence
            .Append(_BegroundInformation.GetComponent<RectTransform>()
                .DOAnchorPos(new Vector2(StartPosition.x, _informationUIPositionYOne), _gameMenuDuration).SetEase(Ease.OutBack));
    }
    private void HideButtonContenerUI()
    {
        InteractableButtonsOff();
        
        Vector2 StartPosition = _ButtonContener.GetComponent<RectTransform>().anchoredPosition;
        
        _animationSequence = DOTween.Sequence();
        _animationSequence
            .Append(_ButtonContener.GetComponent<RectTransform>()
                .DOAnchorPos(new Vector2(StartPosition.x,_buttonContenerUIPositionYTwo),_gameMenuDuration).SetEase(Ease.InBack))
            .OnComplete(()=> _ButtonContener.SetActive(false));
    }
    private void ShowButtonContenerUI()
    {
        InteractableButtonsOn();
            
        Vector2 StartPosition = _ButtonContener.GetComponent<RectTransform>().anchoredPosition;
        
        _ButtonContener.SetActive(true);
        
        _animationSequence = DOTween.Sequence();
        _animationSequence
            .Append(_ButtonContener.GetComponent<RectTransform>()
                .DOAnchorPos(new Vector2(StartPosition.x, _buttonContenerUIPositionYOne), _gameMenuDuration).SetEase(Ease.OutBack));
    }
    private void ResetUIMenu()
    {
        _gameMenu.SetActive(true);
        
        _prefabBuildMenu.GetComponent<CanvasGroup>().alpha = 0;
        _prefabSkillMenu.GetComponent<CanvasGroup>().alpha = 0;
        _prefabPauseMenu.GetComponent<CanvasGroup>().alpha = 0;
        _prefabReseachMenu.GetComponent<CanvasGroup>().alpha = 0;
        
        _prefabBuildMenu.SetActive(_isActiveBuildMenu);
        _prefabSkillMenu.SetActive(_isActiveSkillMenu);
        _prefabPauseMenu.SetActive(_isActivePauseMenu);
        _prefabReseachMenu.SetActive(_isActiveReseachMenu);
        
        for (int i = 0; i < _buttonsPauseMenu.Length; i++)
        {
            _buttonsPauseMenu[i].GetComponent<RectTransform>()
                .DOAnchorPos(new(_positionXTwoButtons,_buttonsPauseMenu[i].GetComponent<RectTransform>().anchoredPosition.y),0f);
        }
    }
    private void SetOnClickButtonsMenu()
    {
        for (int i = 0; i < _buttonsSetActiveBuildMenu.Length; i++)
            _buttonsSetActiveBuildMenu[i].onClick
                .AddListener(() => StartCoroutine(SetActiveBuildMod()));
        
        for (int i = 0; i < _buttonsSetActiveSkillMenu.Length; i++)
            _buttonsSetActiveSkillMenu[i].onClick
                .AddListener(() => StartCoroutine(SetActiveSkilldMod()));

        for (int i = 0; i < _buttonsSetActivePauseMenu.Length; i++)
            _buttonsSetActivePauseMenu[i].onClick
                .AddListener(() => StartCoroutine(SetActivePauseMenu()));
        
        for (int i = 0; i < _buttonsSetActiveReseachMenu.Length; i++)
            _buttonsSetActiveReseachMenu[i].onClick
                .AddListener(() => StartCoroutine(SetActiveResearchMod()));
    }
    private void InteractableButtonsOff()
    {
        foreach (var id in _ButtonsOnContener)
            id.interactable = false;
        
    }
    private void InteractableButtonsOn()
    {
        foreach (var id in _ButtonsOnContener)
            id.interactable = true;
    }

    private void StartEnd(bool isEndGame) =>
        StartCoroutine(EndGame(isEndGame));
    private IEnumerator EndGame(bool isEndGame)
    {
        if(_isActiveBuildMenu)
            _prefabBuildMenu.GetComponent<CanvasGroup>().DOFade(0,_researchMenuDuration);
        else if(_isActiveSkillMenu)
            _prefabSkillMenu.GetComponent<CanvasGroup>().DOFade(0,_researchMenuDuration);
        else if(_isActivePauseMenu)
            _prefabPauseMenu.GetComponent<CanvasGroup>().DOFade(0,_researchMenuDuration);
        else if(_isActiveReseachMenu)
            _prefabReseachMenu.GetComponent<CanvasGroup>().DOFade(0,_researchMenuDuration);
        
        yield return new WaitForSeconds(_researchMenuDuration);
        
        _prefabEndMenu.gameObject.SetActive(true);
        OnGameEnd?.Invoke(isEndGame);
    }
}
