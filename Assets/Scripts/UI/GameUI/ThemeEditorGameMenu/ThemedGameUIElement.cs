using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SlimUI.ModernMenu{
	[System.Serializable]
	public class ThemedGameUIElement : ThemedUIGame {
		[Header("Parameters")]
		Color outline;
		Image image;
		GameObject message;
		public enum OutlineStyle {solidThin, solidThick, dottedThin, dottedThick};
		public bool hasImage = false;
		public bool hasLine = false;
		public bool isText = false;
		

		protected override void OnSkinUI(){
			base.OnSkinUI();

			if(hasImage){
				image = GetComponent<Image>();
				image.color = themeController.currentColor;
			}

			if (hasLine) {
				image = GetComponent<Image>();
				image.color = themeController.lineColor;
			}
			
			if(isText){
				message.gameObject.GetComponent<TextMeshPro>().color = themeController.textColor;
			}
		}
	}
}