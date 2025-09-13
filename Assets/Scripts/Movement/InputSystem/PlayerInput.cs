using UnityEngine;
using UnityEngine.InputSystem;

public class BuilderCameraController : MonoBehaviour, InputActionControls.ICameraActions
{
    private InputActionControls _controls;

    private Vector2 _moveInput;
    private float _zoomInput;
    private Vector2 _mouseDelta;
    private float _rotateInput;

    [Header("References")]
    [SerializeField] private Transform camTransform;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float dragSpeed = 0.5f;
    [SerializeField] private float rotateSpeed = 50f;
    [SerializeField] private float minZoom = 10f;
    [SerializeField] private float maxZoom = 50f;

    private float _targetZoom;
    private Vector3 _dragStart;

    private void Awake()
    {
        _controls = new InputActionControls();
        _controls.Camera.SetCallbacks(this);
    }

    private void OnEnable()
    {
        _controls.Camera.Enable();
        _targetZoom = camTransform.localPosition.y;
    }

    private void OnDisable()
    {
        _controls.Camera.Disable();
    }

    private void Update()
    {
        HandleMovement();
        HandleZoom();
        HandleDrag();
        HandleRotation();
    }

    private void HandleMovement()
    {
        Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 right = new Vector3(transform.right.x, 0f, transform.right.z).normalized;

        Vector3 direction = forward * _moveInput.y + right * _moveInput.x;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }


    private void HandleZoom()
    {
        _targetZoom -= _zoomInput * zoomSpeed;
        _targetZoom = Mathf.Clamp(_targetZoom, minZoom, maxZoom);
        _zoomInput = 0;

        Vector3 pos = camTransform.localPosition;
        pos.y = Mathf.Lerp(pos.y, _targetZoom, Time.deltaTime * 5f);
        camTransform.localPosition = pos;
    }

    private void HandleDrag()
    {
        if (Mouse.current.middleButton.isPressed)
        {
            _mouseDelta = Mouse.current.delta.ReadValue();
            Vector3 move = new Vector3(-_mouseDelta.x, 0, -_mouseDelta.y) * dragSpeed * Time.deltaTime;
            transform.Translate(move, Space.Self);
        }
    }
    
    private void HandleRotation()
    {
        if (Mathf.Abs(_rotateInput) > 0.01f)
        {
            transform.Rotate(Vector3.up, _rotateInput * rotateSpeed * Time.deltaTime, Space.World);
        }
        
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            transform.Rotate(Vector3.up, delta.x * 0.1f, Space.World);
        }

    }

    public void OnMove(InputAction.CallbackContext context) => _moveInput = context.ReadValue<Vector2>();
    public void OnZoom(InputAction.CallbackContext context) => _zoomInput = context.ReadValue<float>();
    public void OnRotateButton(InputAction.CallbackContext context) { }
    public void OnRotate(InputAction.CallbackContext context) {}
}
