using System;
using Skill;
using UnityEngine;
public class SkillPlayerPrefs : MonoBehaviour
{
    public static event Action ApdateSkill;
    public static event Action ApdateSkillPoint;
    
    public static string KeySkillPoint = "SkillPoint";

    public static void SetSkill(NameSkill NameSkill,int Level)
    {
        PlayerPrefs.SetInt(NameSkill.ToString(), Level);
        PlayerPrefs.Save();
        
        PlayerPrefs.SetInt(KeySkillPoint,GetSkillPoints() + 1);
        
        ApdateSkill?.Invoke();
        ApdateSkillPoint?.Invoke();
    }
    
    public static int GetSkill(NameSkill NameSkill) 
        => PlayerPrefs.GetInt(NameSkill.ToString(),0);

    public static void InvokeUpdateSkillPoint() =>
        ApdateSkillPoint?.Invoke();
    
    public static bool UseSkillPoint(int Point)
    {
        if (Point <= GetSkillPoints())
        {
            PlayerPrefs.SetInt(KeySkillPoint,GetSkillPoints() - Point);
            
            ApdateSkillPoint?.Invoke();
            
            return true;
        }
        return false;
    }

    public static int GetSkillPoints() =>
        PlayerPrefs.GetInt(KeySkillPoint,0);
    
}
