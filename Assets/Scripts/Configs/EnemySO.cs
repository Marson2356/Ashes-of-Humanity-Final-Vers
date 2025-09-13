using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Configs/Enemy")]
public class EnemySO : ScriptableObject
{
    public string enemyName;
    public GameObject[] prefabs;
    public int maxHealth;
    public int damage;
    public int speed;
    public float agroRange;
    public float attackDistance;
    public float attackTimer;

    [Header("Unlocking")]
    public int dayToUnlock = 1; 
    public bool hasSpecialPower;

    public GameObject GetRandomPrefab()
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        return prefabs[Random.Range(0, prefabs.Length)];
    }
}