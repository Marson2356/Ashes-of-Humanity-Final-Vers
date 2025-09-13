using System;
using Configs;
using DG.Tweening;
using Skill;
using UnityEngine;

namespace GameLogic
{
    public class Structure : MonoBehaviour, IDamageable
    {
        public string Id { get; private set;}
        private int Health;
       
        private int Workers = 1;
        private int MaxWorkers;
        [SerializeField] private StructuresSO _config;
        public event Action<StructuresSO> OnInit;
        public Action OnTakeDamage; 
        public Action OnDestroyStructure; 
        public bool IsTower = false; 

        private void Start()
        {
            Health = _config.health;
            SetMaxWorkers();
            SkillPlayerPrefs.ApdateSkill += SetMaxWorkers;
        }

        public void Init(StructuresSO config, string id)
        {
            _config = config;
            Id = id;
            OnInit?.Invoke(config);
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            if (Health <= 0)
            {
                OnDestroyStructure?.Invoke();
                this.transform.DOMoveY(this.transform.position.y - this.transform.localScale.y - 2, 3f).OnComplete( Die);
                return;
            }
            
            OnTakeDamage?.Invoke();
            Debug.Log($"Damage. Current health:{Health}");
        }
        
        private void Die()
        {
            Debug.Log("Death");
            Destroy(gameObject);
        }

        public bool IsAlive => Health > 0;
        public int GetCurrentHealth() => Health;
        public int GetMaxHealth() => _config.health;
        public int GetStructureMaxWorkers() => MaxWorkers;
        public int GetStructureWorkers() => Workers;
        public Vector3 GetPosition() => transform.position;
        public int SetStructureWorkers(int workers) => Workers = workers;
        public StructuresSO GetStructure() => _config;

        private void SetMaxWorkers() =>
            MaxWorkers = _config.MaxWorkers + SkillPlayerPrefs.GetSkill(NameSkill.MaxAmountWorker);
        
        private void OnDestroy() => 
            SkillPlayerPrefs.ApdateSkill -= SetMaxWorkers;
    }
}