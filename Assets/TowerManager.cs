using UnityEngine;

public class TowerManager : MonoBehaviour
{
    public static TowerManager Instance;
    private Transform MainTower;

    private void Awake()
    {
        MainTower = GetComponent<Transform>();
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public Transform GetTransform() => MainTower.transform;
}