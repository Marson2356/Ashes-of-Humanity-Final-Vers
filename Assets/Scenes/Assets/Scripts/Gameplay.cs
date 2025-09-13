using UnityEngine;
using UnityEngine.UI;

public class GameplaySettings : MonoBehaviour
{
    public Dropdown languageDropdown;
    public Slider mouseSensitivitySlider;

    public static float mouseSensitivity = 1f;

    void Start()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
        mouseSensitivitySlider.value = mouseSensitivity;

        languageDropdown.value = PlayerPrefs.GetInt("GameLanguage", 0);
    }

    public void SetMouseSensitivity(float value)
    {
        mouseSensitivity = value;
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }

    public void SetLanguage(int langIndex)
    {
        PlayerPrefs.SetInt("GameLanguage", langIndex);
        // Тут підключається локалізація (наприклад через TextMeshPro Localize)
    }

    public void SaveGameplaySettings()
    {
        PlayerPrefs.Save();
    }
}
