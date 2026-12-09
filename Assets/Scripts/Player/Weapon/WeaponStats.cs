using UnityEngine;

namespace Assets.Scripts.Player
{
    public class WeaponStats
    {
        [SerializeField] private float _speed, _damage, _range, _timeBetweenAttack, _duration;

        public WeaponStats(float speed, float damage, float range, float timeBetweenAttack, float duration)
        {
            _speed = speed;
            _damage = damage;
            _range = range;
            _timeBetweenAttack = timeBetweenAttack;
            _duration = duration;
            
    }
        public float Damage => _damage;
    }
}
