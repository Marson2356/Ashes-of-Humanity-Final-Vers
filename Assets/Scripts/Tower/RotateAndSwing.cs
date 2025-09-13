using UnityEngine;

public class RotateAndSwing : MonoBehaviour
{
    [SerializeField] private float rotateSpeed = 30f; 

    [Header("Swing")]
    [SerializeField] private float swayAmount = 15f;
    [SerializeField] private float swaySpeed = 2f;

    [Header("Lifting")]
    [SerializeField] private float bounceAmount = 0.2f;
    [SerializeField] private float bounceSpeed = 2f;

    private Quaternion _initialRotation;
    private Vector3 _initialPosition;

    private float _yRotation;

    private void Start()
    {
        _initialRotation = transform.rotation;
        _initialPosition = transform.position;
    }

    private void Update()
    {
        _yRotation += rotateSpeed * Time.deltaTime;

        float swayX = Mathf.Sin(Time.time * swaySpeed) * swayAmount;
        float swayZ = Mathf.Cos(Time.time * swaySpeed) * swayAmount;

        float bounceY = Mathf.Sin(Time.time * bounceSpeed) * bounceAmount;
        transform.position = _initialPosition + new Vector3(0, bounceY, 0);

        transform.rotation = _initialRotation * Quaternion.Euler(swayX, _yRotation, swayZ);
    }
}