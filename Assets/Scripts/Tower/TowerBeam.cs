using UnityEngine;

public class TowerBeam : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    
    [SerializeField] private Transform _target;
    [SerializeField] private float _beamWidth;
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        if(_lineRenderer == null || _target == null)
            return;
        
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, _target.position);
        _lineRenderer.SetWidth(_beamWidth, _beamWidth);
    }
}
