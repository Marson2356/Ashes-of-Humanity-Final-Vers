using UnityEngine;
using System.Collections;
using Configs;
using DG.Tweening;

public class EnergyShield : MonoBehaviour, IDamageable
{
    [Header("Shield Stats")]
    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private float regenRate = 50f; // HP за секунду
    [SerializeField] private float size = 5f;
    [SerializeField] private float regenDelay = 5f;

    private static int _maxHealthOnStart;
    private static float _sizeOnStart;
    private static float _regenDelayOnStart;

    [Header("References")]
    [SerializeField] private SphereCollider sphereCollider;
    [SerializeField] private Renderer shieldRenderer;

    private int currentHealth;
    private bool isVisible = true;
    private Material shieldMaterial;
    private float lastDamageTime;
    private StructuresSO fakeConfig;
    private ShieldHealth _shieldHealth;

    private Coroutine shieldCoroutine;

    private void Awake()
    {
        _maxHealthOnStart = maxHealth;
        _sizeOnStart = size;
        _regenDelayOnStart = regenDelay;

        currentHealth = PlayerPrefsControler.GetShieldHealth == 0 ? maxHealth : PlayerPrefsControler.GetShieldHealth;

        Skill.SkillMeneger.ShieldSkillDelegate += UpgradeShield;

        if (shieldRenderer != null)
            shieldMaterial = shieldRenderer.material;

        _shieldHealth = FindObjectOfType<ShieldHealth>();
        _shieldHealth.Init(maxHealth, currentHealth);

        fakeConfig = ScriptableObject.CreateInstance<StructuresSO>();
        fakeConfig.priority = 999;

        transform.localScale = Vector3.one * size;
        if (shieldMaterial != null)
            shieldMaterial.SetFloat("_Transparency", 1f);
    }

    private void Update()
    {
        HandleRegen();
        UpdateShaderHealth();

        if (currentHealth >= maxHealth && !isVisible)
        {
            if (shieldCoroutine != null)
                StopCoroutine(shieldCoroutine);
            shieldCoroutine = StartCoroutine(ShieldGrowAndAppear());
        }
    }

    private void OnDestroy()
    {
        Skill.SkillMeneger.ShieldSkillDelegate -= UpgradeShield;
    }

    private void HandleRegen()
    {
        if (currentHealth < maxHealth && Time.time - lastDamageTime >= regenDelay)
        {
            currentHealth += Mathf.RoundToInt(regenRate * Time.deltaTime);
            currentHealth = Mathf.Min(currentHealth, maxHealth);

            _shieldHealth?.SetHealth(currentHealth, maxHealth); 
        }
    }

    private void UpdateShaderHealth()
    {
        if (shieldMaterial != null)
        {
            float percent = (float)currentHealth / maxHealth;
            shieldMaterial.SetFloat("_Health", percent);
        }
    }

    public void TakeDamage(int amount)
    {
        if (!isVisible) return;

        currentHealth -= amount;
        lastDamageTime = Time.time;

        _shieldHealth?.DrainHealth(amount);

        if (currentHealth <= 0 && isVisible)
        {
            currentHealth = 0;
            if (shieldCoroutine != null)
                StopCoroutine(shieldCoroutine);
            shieldCoroutine = StartCoroutine(ShieldFadeAndShrink());
        }

        PlayerPrefsControler.SetShieldHealth(currentHealth);
    }

    private IEnumerator ShieldFadeAndShrink()
    {
        float duration = 1f;
        float t = 0f;
        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.zero;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            transform.localScale = Vector3.Lerp(startScale, endScale, progress);

            float blinkSpeed = Mathf.Lerp(10f, 40f, 1f - (float)currentHealth / maxHealth);
            float alpha = Mathf.Lerp(1f, 0f, progress) * Mathf.Abs(Mathf.Sin(Time.time * blinkSpeed));
            if (shieldMaterial != null)
                shieldMaterial.SetFloat("_Transparency", alpha);

            yield return null;
        }

        transform.localScale = endScale;
        if (shieldRenderer != null)
            shieldRenderer.enabled = false;
        if (sphereCollider != null)
            sphereCollider.enabled = false;

        isVisible = false;
    }

    private IEnumerator ShieldGrowAndAppear()
    {
        isVisible = true;
        if (shieldRenderer != null)
            shieldRenderer.enabled = true;
        if (sphereCollider != null)
            sphereCollider.enabled = true;

        float duration = 1f;
        float t = 0f;
        Vector3 startScale = Vector3.zero;
        Vector3 endScale = Vector3.one * size;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            transform.localScale = Vector3.Lerp(startScale, endScale, progress);

            if (shieldMaterial != null)
                shieldMaterial.SetFloat("_Transparency", progress);

            yield return null;
        }

        transform.localScale = endScale;
        if (shieldMaterial != null)
            shieldMaterial.SetFloat("_Transparency", 1f);
    }

    void OnTriggerEnter(Collider other)
    {
        EnemyBrain brain = other.GetComponent<EnemyBrain>();
        if (brain != null)
        {
            brain.SwitchTarget(this);
        }
    }

    public StructuresSO GetStructure() => fakeConfig;
    public bool IsAlive => currentHealth > 0;

    public Vector3 GetPosition() => transform.position;

    public static int GetMaxHealth() => _maxHealthOnStart;
    public static float GetRegenRate() => _regenDelayOnStart;
    public static float GetSize() => _sizeOnStart;

    public float GetRadius() => sphereCollider != null ? sphereCollider.radius * transform.lossyScale.x : 0f;

    public void UpgradeShield(float number,Skill.ShildSkillName name)
    {
        if (name == Skill.ShildSkillName.MaxHealth)
            UpdateMaxHealth((int)number);
        else if (name == Skill.ShildSkillName.Size)
            UpdateSize(number);
        else if (name == Skill.ShildSkillName.RegenRate)
            UpdateRegen(number);
        else if (name == Skill.ShildSkillName.Damage)
            UpdateDamega((int)number);
    }

    public void UpdateMaxHealth(int extraHealth)
    {
        maxHealth = extraHealth;
        currentHealth = extraHealth;
        _shieldHealth?.SetHealth(currentHealth, maxHealth); 
    }
    public void UpdateSize(float sizeMultiplier)
    {
        size = sizeMultiplier;
        transform.DOScale(Vector3.one * size, 0.5f) 
            .SetEase(Ease.OutBack);   
        currentHealth = maxHealth;
    }
    public void UpdateRegen(float extraRegen)
    {
        regenRate = extraRegen;
        currentHealth = maxHealth;
    }
    public void UpdateDamega(int DamegaShield)
    {
    }
}
