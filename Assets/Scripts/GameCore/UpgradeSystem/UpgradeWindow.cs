using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts.GameCore.UpdateSystem;
using Assets.Scripts.GameCore.Pause;

namespace Assets.Scripts.GameCore.UpgradeSystem
{
    public class UpgradeWindow: MonoBehaviour
    {
        [SerializeField] private List<CardHolder> _allCards = new List<CardHolder>();
        [Header("WeaponCards")]
        [SerializeField] private CardHolder _fireball;
        [SerializeField] private CardHolder _aura;
        [SerializeField] private CardHolder _suriken;
        [SerializeField] private CardHolder _frost;
        [SerializeField] private CardHolder _trap;
        [SerializeField] private CardHolder _bow;

        private List<CardHolder> _cardsInPool = new List<CardHolder>();
        private PlayerUpgrade _playerUpgrade;
        private GamePause _gamePause;

        private void Start()
        {
            _allCards.Add(_fireball);
            _allCards.Add(_aura);
            _allCards.Add(_suriken);
            _allCards.Add(_frost);
            _allCards.Add(_trap);
            _allCards.Add(_bow);
        }

        private void OnEnable()
        {
            _gamePause.SetPause(true);
        }
        public void Upgrade(int id)
        {
            
        }
        private void CheckWeaponLevels()
        {

        }
    }
}