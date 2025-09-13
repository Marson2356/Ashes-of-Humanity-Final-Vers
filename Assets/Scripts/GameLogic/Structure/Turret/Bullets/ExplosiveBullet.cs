namespace GameLogic.Turret.Bullets
{
    using UnityEngine;

    public class ExplosiveBullet : Bullet
    {
        [SerializeField] private float _explosionRadius = 5f;
        [SerializeField] private float _explosionForce = 500f;
        [SerializeField] private LayerMask _enemyLayer;
        [SerializeField] private GameObject _explosionPrefab;

        protected override void OnTriggerEnter(Collider other)
        {
            if (other.gameObject == _owner) return;


            Collider[] hits = Physics.OverlapSphere(transform.position, _explosionRadius, _enemyLayer);
            foreach (var hit in hits)
            {
                if (hit.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.TakeDamage(_damage);
                }

                if (hit.attachedRigidbody != null)
                {
                    hit.attachedRigidbody.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
                }
            }

            if (_explosionPrefab != null)
                Instantiate(_explosionPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1, 0.5f, 0, 0.3f);
            Gizmos.DrawSphere(transform.position, _explosionRadius);
        }
    }
}
