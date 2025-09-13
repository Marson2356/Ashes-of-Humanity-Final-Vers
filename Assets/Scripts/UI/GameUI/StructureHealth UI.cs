using GameLogic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Structure targetStructure;
    public Image fillImage;
    public Vector3 offset;

    private void Update()
    {
        if (targetStructure == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Camera.main.WorldToScreenPoint(targetStructure.transform.position + offset);
    }

    public void UpdateHealth()
    {
        float healthPercent = (float)targetStructure.GetCurrentHealth() / targetStructure.GetMaxHealth();
        fillImage.fillAmount = healthPercent;
    }

    public void Show()
    {
        GetComponent<CanvasGroup>().alpha = 1;
    }

    public void Hide()
    {
        GetComponent<CanvasGroup>().alpha = 0;
    }
}