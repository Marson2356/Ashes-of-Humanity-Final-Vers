
using System.Collections.Generic;
using StaticData;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Animator _cameraUI;
    
    [Header("Animation Clip")]
    [SerializeField] private AnimationClip _idelAnimationClip;
    [SerializeField] private AnimationClip _positionOneAnimationClip; 
    [SerializeField] private AnimationClip _positionTwoAnimationClip;

    [Header("MainMenu Buttons")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _SettingButton;
    [SerializeField] private Button _ExitButton;
    
    [Header("Play Panel")]
    [SerializeField] private GameObject _playMenu;
    [SerializeField] private Button _newGameButton;
    [SerializeField] private Button _continueButton;
    
    [Header("Settings Menu")]
    [SerializeField] private GameObject _settingsMenu;
    [SerializeField] private Button _returnButton;
    [SerializeField] private Button _gameButton;
    [SerializeField] private Button _controlButton;
    [SerializeField] private Button _videoButton;
    [SerializeField] private Button _keyBindingButton;
    
    [Header("Settings Panel")] 
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _controlPanel;
    [SerializeField] private GameObject _videoPanel;
    [SerializeField] private GameObject _keyBindingsPanel;
    
    private List<GameObject> SettingsPanel = new();
    
    [Header("Exit Panel")]
    [SerializeField] private GameObject _exitPanel;
    [SerializeField] private Button _exitTrueButton;
    [SerializeField] private Button _exitFalseButton;


    private void Awake()
    {
        SettingsPanel.Add(_gamePanel);
        SettingsPanel.Add(_controlPanel);
        SettingsPanel.Add(_videoPanel);
        SettingsPanel.Add(_keyBindingsPanel);
        
        SetButtonsOnStart();
    }
    private void Start()
    {
        ResetMainMenu();
    }
    private void OnDestroy()
    {
        SettingsPanel.Clear();
        
        SetButtonsOnExit();
    }
    private void SetButtonsOnStart()
    {
        _SettingButton.onClick.AddListener(() => _cameraUI.Play(_positionOneAnimationClip.name));
        _returnButton.onClick.AddListener(() => _cameraUI.Play(_positionTwoAnimationClip.name));
        
        _gameButton.onClick.AddListener(() => SetPanelSetings(_gamePanel)); 
        _controlButton.onClick.AddListener(() => SetPanelSetings(_controlPanel)); 
        _videoButton.onClick.AddListener(() => SetPanelSetings(_videoPanel)); 
        _keyBindingButton.onClick.AddListener(() => SetPanelSetings(_keyBindingsPanel)); 
                
        _exitTrueButton.onClick.AddListener(() =>  Application.Quit());
        _exitFalseButton.onClick.AddListener(() => _exitPanel.SetActive(false));
        
        _continueButton.onClick.AddListener(OnClickContinueButton);
        _newGameButton.onClick.AddListener(OnClickNewGameButton);
        
        _playButton.onClick.AddListener(OnClickPlayButton);
        _ExitButton.onClick.AddListener(OnClickExitButton);
    }
    private void SetButtonsOnExit()
    {
        _SettingButton.onClick.RemoveListener(() => _cameraUI.Play(_positionTwoAnimationClip.name));
        _returnButton.onClick.RemoveListener(() => _cameraUI.Play(_positionOneAnimationClip.name));
        
        _playButton.onClick.RemoveListener(OnClickPlayButton);
        _ExitButton.onClick.RemoveListener(OnClickExitButton);
    }
    private void OnClickPlayButton()
    {
        _exitPanel.SetActive(false);
        _playMenu.SetActive(true);
    }
    private void OnClickNewGameButton()
    {
        _continueButton.interactable = false;
        _newGameButton.interactable = false;
        
        Bootstrapper.Instance.NewGame();
        Bootstrapper.Instance.OnSceneChange((int)Scenes.Game);
    }
    private void OnClickContinueButton()
    {
        _continueButton.interactable = false;
        _newGameButton.interactable = false;
        
        Bootstrapper.Instance.LoadGameAndScene();
    }
    
    private void OnClickExitButton()
    {
        _playMenu.SetActive(false);
        _exitPanel.SetActive(true);
    }
    
    private void SetPanelSetings(GameObject panel)
    {
        foreach (var panelId in SettingsPanel)
        {
            if (panelId != panel)
                panelId.SetActive(false);
            else
                panelId.SetActive(true);
        }
    }

    private void ResetMainMenu()
    {
        SetPanelSetings(_gamePanel);
        _exitPanel.SetActive(false);
        _playMenu.SetActive(false);
        
        _continueButton.interactable = true;
        _newGameButton.interactable = true;
    }
}
 