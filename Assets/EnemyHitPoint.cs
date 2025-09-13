using UnityEngine;

public class EnemyHitPoint : MonoBehaviour
{
    [SerializeField] private Transform hitPoint;
    private Transform HitPoint => hitPoint;

    public Transform GetHitPoint()
    {
        return hitPoint;
    }
}

