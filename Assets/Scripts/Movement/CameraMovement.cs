using System;
using UnityEngine;

namespace Movement
{
    public class CameraMovement : MonoBehaviour
    {
        private Camera _camera;
        [SerializeField] private float _speed = 10f;
        [SerializeField] private float _zoomSpeed = 5f;
        [SerializeField] private float _minZoom = 5f;
        [SerializeField] private float _maxZoom = 50f;
        
        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            MoveCamera();
            ZoomCamera();
        }

        private void MoveCamera()
        {
            Vector3 moveDirection = Vector3.zero;

            if (Input.GetKey(KeyCode.W))
                moveDirection += _camera.transform.forward;

            if (Input.GetKey(KeyCode.S))
                moveDirection -= _camera.transform.forward;

            if (Input.GetKey(KeyCode.D))
                moveDirection += _camera.transform.right;

            if (Input.GetKey(KeyCode.A))
                moveDirection -= _camera.transform.right;

            if (Input.GetKey(KeyCode.LeftShift))
                moveDirection *= 2;

            moveDirection.y = 0;

            transform.position += moveDirection * _speed * Time.deltaTime;
        }

        private void ZoomCamera()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            float newSize = _camera.fieldOfView - scroll * _zoomSpeed;
            _camera.fieldOfView = Mathf.Clamp(newSize, _minZoom, _maxZoom);
        }
    }
}