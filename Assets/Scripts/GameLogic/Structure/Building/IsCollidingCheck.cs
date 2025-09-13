using UnityEngine;

public class IsCollidingCheck : MonoBehaviour
{
    private LayerMask groundLayer;
    private float checkDistance = 2f;

    public void SetGroundLayer(LayerMask mask)
    {
        groundLayer = mask;
    }

    public bool IsPlaceable()
    {
        return Physics.Raycast(transform.position, Vector3.down, 2f, groundLayer);
    }

}