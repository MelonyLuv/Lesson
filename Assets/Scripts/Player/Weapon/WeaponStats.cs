using UnityEngine;

namespace Assets.Scripts.Player
{
    [System.Serializable]
    public class WeaponStats
    {
        [SerializeField] private float _speed, _damage, _range, _timeBetweenAttack, _duration;

        public WeaponStats(float Speed, float Damage, float Range, float TimeBetweenAttack, float Duration)
        {
            _speed = Speed;
            _damage = Damage;
            _range = Range;
            _timeBetweenAttack = TimeBetweenAttack;
            _duration = Duration;
        }

        public float Damage => _damage;
        public float Speed => _speed;
        public float Range => _range;
        public float Duration => _duration;
        public float TimeBetweenAttack => _timeBetweenAttack;

    }
}
      