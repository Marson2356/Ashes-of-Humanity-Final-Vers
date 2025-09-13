using System;
using SlimUI.ModernMenu;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;

public class ColorsControlerMeinMenu : MonoBehaviour
{
    public enum Theme {custom1, custom2, custom3};
    [Header("Color SETTINGS")]
    public Theme theme;
    private int themeIndex;
    public ThemedUIData themeController;


    private void Awake()
    {
        SetThemeColors();
    }

    private void SetThemeColors()
    {
        switch (theme)
        {
            case Theme.custom1:
                themeController.currentColor = themeController.custom1.graphic1;
                themeController.textColor = themeController.custom1.text1;
                themeIndex = 0;
                break;
            case Theme.custom2:
                themeController.currentColor = themeController.custom2.graphic2;
                themeController.textColor = themeController.custom2.text2;
                themeIndex = 1;
                break;
            case Theme.custom3:
                themeController.currentColor = themeController.custom3.graphic3;
                themeController.textColor = themeController.custom3.text3;
                themeIndex = 2;
                break;
            default:
                Debug.Log("Invalid theme selected.");
                break;
        }
    }
}
