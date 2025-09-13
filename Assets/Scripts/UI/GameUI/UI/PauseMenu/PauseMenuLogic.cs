using UnityEngine;
using UnityEngine.UI;
using StaticData;

public class PauseMenuLogic : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button SettingsButton;
    [SerializeField] private Button MainMenuButton;
    [SerializeField] private Button QuitButton;

    private void Start()
    {
        QuitButton.onClick.AddListener(ExitGameButton);
        MainMenuButton.onClick.AddListener(() =>Bootstrapper.Instance.OnSceneChange((int)Scenes.MainMenu));
    }

    private void OnDestroy()
    {
        QuitButton.onClick.RemoveAllListeners();
        MainMenuButton.onClick.RemoveAllListeners();
    }


    private void ExitGameButton()
    {
#if UNITY_EDITOR
        // Якщо ми у редакторі — зупиняємо гру
        UnityEditor.EditorApplication.isPlaying = false;
#else
        
        // Якщо це збілджена гра — закриваємо додаток
        Application.Quit();
#endif
    }
}
