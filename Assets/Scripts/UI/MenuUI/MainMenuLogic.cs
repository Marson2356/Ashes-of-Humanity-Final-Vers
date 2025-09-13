using DefaultNamespace.Saving;
using StaticData;
using UI.MVVM;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MainMenuLogic : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button quitButton;
    private ResourceViewModel _resourceViewModel;
    
    [Inject]
    public void Construct(ResourceViewModel resourceViewModel)
    {
        _resourceViewModel = resourceViewModel;
    }
    private void Start()
    {
        playButton.onClick.AddListener(OnPlayButtonClick);
        newGameButton.onClick.AddListener(OnNewGameButton);
        quitButton.onClick.AddListener(OnQuiteButton);
        
        
        
        Bootstrapper.Instance.OnNewGameStarted += _resourceViewModel.ClearResources;
        
        if (!SaveSystem.HasSave())
        {
            playButton.interactable = false;
        }
    }

    private void OnDestroy()
    {
        playButton.onClick.RemoveListener(OnPlayButtonClick);
        newGameButton.onClick.RemoveListener(OnNewGameButton);
        quitButton.onClick.RemoveListener(OnQuiteButton);
        
        Bootstrapper.Instance.OnNewGameStarted -= _resourceViewModel.ClearResources;
    }

    private void OnNewGameButton()
    {
        Bootstrapper.Instance.NewGame();
        Bootstrapper.Instance.OnSceneChange((int)Scenes.Game);
    }

    private void OnPlayButtonClick()
    {
        Bootstrapper.Instance.LoadGameAndScene();
    }

    private void OnQuiteButton()
    {
        Bootstrapper.Instance.SaveGame(_resourceViewModel);
        _resourceViewModel.SaveResources();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
