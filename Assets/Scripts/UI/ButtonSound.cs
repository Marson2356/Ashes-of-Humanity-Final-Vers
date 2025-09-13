using System;
using UnityEngine;
using UnityEngine.UI;


[DisallowMultipleComponent]
public class ButtonSound : MonoBehaviour
{
   private Button _button;

   private void Start()
   {
      _button = this.GetComponent<Button>();
      _button.onClick.AddListener(() => Bootstrapper.Instance.OnClick());
   }
   
   private void OnDestroy() => _button.onClick.RemoveAllListeners();
}
