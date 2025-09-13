using System;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UI
{
    public class MainUIControl : MonoBehaviour
    {
        [Header("MeinMenu")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingButton;
        [SerializeField] private Button _exitButton;
        
        [Header("SettingMenu")]
        [SerializeField] private Button _returnButton;
        
        [Header("PlayButtom")]
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _loadGameButton;
        
        [Header("Animation")]
        [SerializeField] private Animator _UIAnimator;
         private string _moveToSettingsAnimation = "Setting";
         private string _moveToMainMenuAnimation = "Menu";

        private DOTween _doTween;

        private void Awake()
        {
            _settingButton.onClick.AddListener(OnClickSettingButton);
            _returnButton.onClick.AddListener(OnClickReturnButton);
        }

        private void OnDestroy()
        {
            _playButton.onClick.RemoveAllListeners();
            _settingButton.onClick.RemoveAllListeners();
            _exitButton.onClick.RemoveAllListeners();
            _continueButton.onClick.RemoveAllListeners();
            _newGameButton.onClick.RemoveAllListeners();
            _loadGameButton.onClick.RemoveAllListeners();
            _returnButton.onClick.RemoveAllListeners();
        }

        private void OnClickOnButton()
        {
        }
        
        private void OnClickReturnButton() =>
            _UIAnimator.SetTrigger(_moveToMainMenuAnimation);


        private void OnClickSettingButton() =>
            _UIAnimator.SetTrigger(_moveToSettingsAnimation);



    }
}

