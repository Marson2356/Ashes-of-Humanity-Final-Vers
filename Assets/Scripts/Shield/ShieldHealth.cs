using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using UnityEngine.InputSystem;

public class ShieldHealth : MonoBehaviour
{
    [SerializeField] private Image _healthFillImage;
    [SerializeField] private Image _healthTrailingFillImage;
    [SerializeField] private float _trailDelay = 0.4f;

    [SerializeField] private TextMeshProUGUI _healthText;

    private float _maxHealth;
    private float _currentHealth;

    public void Init(float maxHealth, float currentHealth)
    {
        _maxHealth = maxHealth;
        _currentHealth = currentHealth;

        _healthFillImage.fillAmount = 1f;
        _healthTrailingFillImage.fillAmount = 1f;
        _healthText.text = $"{Mathf.RoundToInt(_currentHealth)} / {_maxHealth}";
    }

    public void DrainHealth(int amount)
    {
        _currentHealth -= amount;
        if (_currentHealth < 0)
            _currentHealth = 0;

        UpdateUI();
    }

    public void RestoreHealth(int amount)
    {
        _currentHealth += amount;
        if (_currentHealth > _maxHealth)
            _currentHealth = _maxHealth;

        UpdateUI();
    }

    public void SetHealth(float current, float max)
    {
        _currentHealth = Mathf.Clamp(current, 0, max);
        _maxHealth = max;
        UpdateUI();
    }

    public float GetCurrentHealth()
    {
        return _currentHealth;
    }

    public float GetMaxHealth()
    {
        return _maxHealth;
    }

    private void UpdateUI()
    {
        float ratio = _currentHealth / _maxHealth;
        _healthText.text = $"{Mathf.RoundToInt(_currentHealth)} / {_maxHealth}";

        Sequence sequence = DOTween.Sequence();
        sequence.Append(_healthFillImage.DOFillAmount(ratio, 0.25f))
            .SetEase(Ease.InOutSine);
        sequence.AppendInterval(_trailDelay);
        sequence.Append(_healthTrailingFillImage.DOFillAmount(ratio, 0.3f))
            .SetEase(Ease.InOutSine);

        sequence.Play();
    }
}