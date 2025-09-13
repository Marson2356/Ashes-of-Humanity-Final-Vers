using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Bullet : MonoBehaviour
{
    [SerializeField] protected float _speed = 10f;
    [SerializeField] protected float _maxDistance = 20f;

    protected int _damage;
    protected Vector3 _direction;
    protected Vector3 _startPosition;
    protected GameObject _owner;

    public virtual void Init(int damage, Vector3 direction, GameObject owner = null)
    {
        _damage = damage;
        _direction = direction.normalized;
        _startPosition = transform.position;
        _owner = owner;
    }

    protected virtual void Update()
    {
        transform.position += _direction * _speed * Time.deltaTime;

        if (_direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(_direction);

        if (Vector3.Distance(_startPosition, transform.position) >= _maxDistance)
            Destroy(gameObject);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == _owner) return;

        if (other.TryGetComponent<EnergyShield>(out var shield))
        {
            return; 
        }

        if (other.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.TakeDamage(_damage);
        }

        Destroy(gameObject);
    }
}