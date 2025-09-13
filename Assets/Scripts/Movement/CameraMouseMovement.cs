using UnityEngine;

namespace Movement
{
    public class CameraMouseMovement : MonoBehaviour

    {
    [SerializeField] private float dragSpeed = 2f;
    private Vector3 lastMousePosition;

    private void Update()
    {
        GetLastMousePosition();
        DragCamera();
    }

    private void DragCamera()
    {
        if (Input.GetMouseButton(2))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            transform.Translate(-delta.x * dragSpeed * Time.deltaTime, 0, -delta.y * dragSpeed * Time.deltaTime,
                Space.World);
            lastMousePosition = Input.mousePosition;
        }
    }

    private void GetLastMousePosition()
    {
        if (Input.GetMouseButtonDown(2))
        {
            lastMousePosition = Input.mousePosition;
        }
    }
    }
}