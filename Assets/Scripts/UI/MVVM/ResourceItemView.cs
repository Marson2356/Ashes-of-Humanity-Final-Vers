using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MVVM
{
    public class ResourceItemView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private TMP_Text productionText;

        public void SetIcon(Sprite sprite)
        {
            _icon.sprite = sprite;
        }

        public void UpdateText(int value, ResourceType type, Sprite icon, float productionPerMinute = 0f)
        {
            text.text = value.ToString();
            if (icon != null)
                _icon.sprite = icon;
            
            if (productionText != null)
            {
                if (Mathf.Abs(productionPerMinute) > 0.01f)
                    productionText.text = $"+{productionPerMinute:F1}/m";
                else
                    productionText.text = "0/m";
            }
        }
    }
}