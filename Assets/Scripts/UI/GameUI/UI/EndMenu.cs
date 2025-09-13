using System;
using DG.Tweening;
using StaticData;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndMenu : MonoBehaviour
{
    [Header("Setting")] [SerializeField] private float duration;
    [SerializeField] private Color _loseEndColor;
    [SerializeField] private string _loseNameTxt;
    [SerializeField] private string _loseTxt;
    [SerializeField] private Color _winEndColor;
    [SerializeField] private string _winNameTxt;
    [SerializeField] private string _winTxt;

    [Header("UI Elements")] [SerializeField]
    private TextMeshProUGUI _nameEnd;

    [SerializeField] private TextMeshProUGUI _descriptionEnd;
    [SerializeField] private Button _buttonExit;
    [SerializeField] private Button _buttonMainMenu;
    [SerializeField] private Image _beground;

    private CanvasGroup _canvasGroup;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        if (_canvasGroup.alpha > 0)
            _canvasGroup.alpha = 0;

        _buttonExit.onClick.AddListener(ExitGame);
        _buttonMainMenu.onClick.AddListener(MainMenu);

        GameUILogic.OnGameEnd += SetEnd;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            this.gameObject.SetActive(false);
            _canvasGroup.alpha = 0;
            Lose();
        }
        else if (Input.GetKeyDown(KeyCode.W))
        {
            this.gameObject.SetActive(false);
            _canvasGroup.alpha = 0;
            Win();
        }
    }

    void OnDestroy()
    {
        _buttonExit.onClick.RemoveAllListeners();
        _buttonMainMenu.onClick.RemoveAllListeners();

        GameUILogic.OnGameEnd -= SetEnd;
    }

    private void ExitGame()
    {
        Debug.Log("Exit Game");
        Bootstrapper.Instance.CurrentSaveData = new SaveData();
        PlayerPrefs.DeleteAll();

#if UNITY_EDITOR
        // Якщо ми у редакторі — зупиняємо гру
        UnityEditor.EditorApplication.isPlaying = false;
#else

        // Якщо це збілджена гра — закриваємо додаток
        Application.Quit();
#endif
    }
    
    private void MainMenu()
    {
        Debug.Log("MainMenu");
        Bootstrapper.Instance.CurrentSaveData = new SaveData();
        PlayerPrefs.DeleteAll();
        
        Bootstrapper.Instance.OnSceneChange((int)Scenes.MainMenu);
    }


    private void SetEnd(bool isWin)
    {
        if (isWin)
            Win();
        else
            Lose();
    }

    private void Lose()
    {
        _nameEnd.text = _loseNameTxt;
        _descriptionEnd.text = _loseTxt;
        _beground.color = _loseEndColor;

        this.gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, duration);
    }

    private void Win()
    {
        _nameEnd.text = _winNameTxt;
        _descriptionEnd.text = _winTxt;
        _beground.color = _winEndColor;

        gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, duration);
    }
}
