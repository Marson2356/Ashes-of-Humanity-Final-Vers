using System;
using System.Collections;
using System.Collections.Generic;
using Ami.BroAudio;
using Configs;
using DG.Tweening;
using UnityEngine;

namespace GameLogic.Turret
{
    public class Turret : MonoBehaviour
    {
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private LayerMask _enemyLayer;

        private ParticleSystem _fireParticle;
        private TurretSO _config;
        private float _fireCooldown;
        private readonly List<GameObject> _enemiesInRange = new();

        private bool _isReady;
        private Tweener _animation;

        public event Action<TurretSO> OnInit;

        public void Init(TurretSO config)
        {
            if (config == null)
            {
                Debug.LogError("Turret.Init: Config is NULL!");
                return;
            }

            _config = config;
            _isReady = true;

            OnInit?.Invoke(config);

            if (_firePoint != null)
                _fireParticle = _firePoint.GetComponentInChildren<ParticleSystem>();

            var rangeCollider = gameObject.AddComponent<SphereCollider>();
            rangeCollider.isTrigger = true;
            rangeCollider.radius = _config.Range;
        }

        private void OnDestroy() => KillAnimation();

        private void KillAnimation()
        {
            if (_animation != null && _animation.active) _animation.Kill();
        }

        private void Update()
        {
            if (!_isReady || _config == null) return;

            if (_fireCooldown > 0) _fireCooldown -= Time.deltaTime;

            _enemiesInRange.RemoveAll(e => e == null || 
                                           (e.TryGetComponent<EnemyBrain>(out var brain) && brain.IsAlive == false));



            if (_enemiesInRange.Count == 0) return;

            GameObject target = null;
            foreach (var enemy in _enemiesInRange)
            {
                if (enemy != null && Vector3.Distance(transform.position, enemy.transform.position) <= _config.Range)
                {
                    target = enemy;
                    break;
                }
            }

            if (target == null) return;

            KillAnimation();
            _animation = transform.DOLookAt(target.transform.position, 0.1f, AxisConstraint.Y);

            if (_fireCooldown <= 0f)
            {
                if (_config.CanFireBurst)
                    StartCoroutine(FireBurst(target));
                else
                    Shoot(target);
            }
        }

        private void Shoot(GameObject target)
        {
            if (!target || _bulletPrefab == null || _firePoint == null) return;

            _fireParticle?.Play();
            BroAudio.Play(_config.turretSound);

            Vector3 direction = (target.transform.position - _firePoint.position).normalized;

            GameObject bullet = Instantiate(_bulletPrefab, _firePoint.position, Quaternion.LookRotation(direction));
            if (bullet.TryGetComponent(out Bullet bulletComp))
            {
                bulletComp.Init(_config.Damage, direction, gameObject);
            }

            _fireCooldown = 1f / _config.FireRate;
        }

        private IEnumerator FireBurst(GameObject target)
        {
            for (int i = 0; i < _config.BurstCount; i++)
            {
                Shoot(target);
                yield return new WaitForSeconds(_config.BurstDelay);
            }

            _fireCooldown = 1f / _config.FireRate;
        }

        private void OnTriggerEnter(Collider other)
        {
            if ((_enemyLayer.value & (1 << other.gameObject.layer)) > 0)
                _enemiesInRange.Add(other.gameObject);
        }

        private void OnTriggerExit(Collider other)
        {
            _enemiesInRange.Remove(other.gameObject);
        }

        private void OnDrawGizmosSelected()
        {
            if (_config != null)
            {
                Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
                Gizmos.DrawSphere(transform.position, _config.Range);
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, _config.Range);
            }
        }
    }
}


