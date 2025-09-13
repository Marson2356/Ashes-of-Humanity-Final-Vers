using UnityEngine;

public class ResetSave : MonoBehaviour
{
   public bool NeedRestart;
   void Awake()
   {
      if(NeedRestart)
         PlayerPrefs.DeleteAll();
   }

   void OnDestroy()
   {
      if(NeedRestart)
         PlayerPrefs.DeleteAll();
   }
}
