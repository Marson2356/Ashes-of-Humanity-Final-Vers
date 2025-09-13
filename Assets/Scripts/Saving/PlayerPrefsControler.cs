using System;
using UnityEngine;

public enum KeyName
{
    DayCount,
    GameTime,
    TimeNumber,
    ShieldHealth
}

public static class PlayerPrefsControler
{
    private const string DayCount = "DayCount";
    public static Action OnDayCountSet;
    
    private const string TimeGame = "GameTime";
    public static Action OnGameTimeSet;
    
    private const string TimeNumber = "TimeNumber";
    
    private const string ShieldHealth = "ShieldHealth";
    
    public static void SetDayCount(int number)
    {
        PlayerPrefs.SetInt(DayCount, number);
        PlayerPrefs.Save();
        
        OnDayCountSet?.Invoke();
    }
    
    public static void SetGameTime(string time)
    {
        PlayerPrefs.SetString(TimeGame, time);
        PlayerPrefs.Save();
        
        OnGameTimeSet?.Invoke();
    }
    
    public static void SetTimeNumber(float number)
    {
        PlayerPrefs.SetFloat(TimeNumber, number);
        PlayerPrefs.Save();
    }
    
    public static void SetShieldHealth(int number)
    {
        PlayerPrefs.SetInt(ShieldHealth, number);
        PlayerPrefs.Save();
    }
    
    public static int GetDayCount =>
        PlayerPrefs.GetInt(DayCount, 0);
    
    public static int GetShieldHealth =>
        PlayerPrefs.GetInt(ShieldHealth, 0);
    
    public static string GetGameTime =>
        PlayerPrefs.GetString(TimeGame,"eror");
    public static float GetTimeNumber => 
        PlayerPrefs.GetFloat(TimeNumber, 0);
    
    /*public static int GetInt(KeyName key) =>
        PlayerPrefs.GetInt(key.ToString(), 0);
    
    public static string GetString(KeyName key) =>
        PlayerPrefs.GetString(key.ToString(),"eror");
    
    public static float GetFloat(KeyName key) => 
        PlayerPrefs.GetFloat(key.ToString(), 0);*/
}