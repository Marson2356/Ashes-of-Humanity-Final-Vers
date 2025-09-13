using DG.Tweening;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    private Transform cameraTransform;


    private void Start()
    {
        cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        transform.DORotate( new Vector3(0,cameraTransform.rotation.eulerAngles.y,0), 0.5f);
       
        transform.DOScale(Camera.main.transform.position.y / 15, 0.5f);
    }
}
