using NUnit.Framework;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Zenject;
using Assets.Scripts.Enemy;
using System.ComponentModel;
using Random = UnityEngine.Random;

namespace Assets.Scripts.Player.Weapon
{
    public abstract class BaseWeapon : MonoBehaviour
    {

        [SerializeField] private List<WeaponStats> _weaponStats = new List<WeaponStats>();
        [SerializeField] protected float _damage;
        private DiContainer _diContainer;
        private int _currentLevel = 1;
        private int _maxLevel = 8;
        public List<WeaponStats> WeaponStats => _weaponStats;
        public float Damage => _damage;
        public int MaxLevel => _maxLevel;
        public int CurrentLevel => _currentLevel;

        private void Awake() => _diContainer.Inject(this);

        protected virtual void Start()
        {
            SetStats(0);
        }


        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out EnemyHealth enemy))
            {
                float damage = Random.Range(_damage / 2f, _damage * 1.5f);
                enemy.TakeDamage(damage);
                Debug.Log("ОГНЕННЫЙ ШАР СТОЛКНУЛСЯ С: " + other.name);
            }
        }

        protected virtual void SetStats(int value) => _damage = _weaponStats[value].Damage;


        [Inject]
        private void Construct(DiContainer dicontainer)
        {
            _diContainer = dicontainer;
        }

        public virtual void LevelUp()
        {
            if (_currentLevel < _maxLevel)
            {
                _currentLevel++;

                SetStats(_currentLevel - 1);
            }
        }
    }
}