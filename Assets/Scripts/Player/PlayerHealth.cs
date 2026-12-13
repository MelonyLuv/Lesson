using Assets.Scripts.GameCore.Health;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;

namespace Player
{
    public class PlayerHealth : objectHealth
    {
        public Action OnHealthChanged;
        private WaitForSeconds _regenerationInterval = new WaitForSeconds(5f);
        private float _regenerationValue = 1f;

        private void Start() => StartCoroutine(Regeneration());
        public void Heal(float value)
        {
            TakeHeal(value);
            OnHealthChanged?.Invoke();
        }
        public override void TakeDamage(float damage)
        {
            base.TakeDamage(damage);
            OnHealthChanged?.Invoke();
            if (CurrentHealth <= 0)
                Debug.Log("Игрок умер");
        }
        public void UpgradeHealth()
        {
            _currentHealth += 10;
            _maxHealth += 10;
        }

        public void UpgradeRegeneration()
        {
            _regenerationValue++;
        }

        private IEnumerator Regeneration()
        {
            while (true)
            {
                TakeHeal(_regenerationValue);
                OnHealthChanged?.Invoke();
                yield return _regenerationInterval;
            }
        }
    }
}