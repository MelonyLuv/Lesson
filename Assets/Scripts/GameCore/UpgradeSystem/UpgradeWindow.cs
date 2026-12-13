using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts.GameCore.UpdateSystem;
using Assets.Scripts.GameCore.Pause;
using Zenject;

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
            ClearPool();
            CheckWeaponLevels();
        }

        private void OnGUI() => GetRandomCard();
        private void OnDisable()
        {
            _gamePause.SetPause(false);
            ClearPool();
            CheckWeaponLevels();

        }
        public void Upgrade(int id)
        {
            switch (id)
            {
                case 1:
                    _playerUpgrade.UpgradeHealth();
                    break;
                case 2:
                    _playerUpgrade.UpgradeSpeed();
                    break;
                case 3:
                    _playerUpgrade.UpgradeRegeneration();
                    break;
                case 4:
                    _playerUpgrade.UpgradeRangeExp();
                    break;
                case 5:
                    _playerUpgrade.UpgradeWeapon(_playerUpgrade.FireBallWeapon);
                    break;
                case 6:
                    _playerUpgrade.UpgradeWeapon(_playerUpgrade.FrostBoltWeapon);
                    break;
                case 7:
                    _playerUpgrade.UpgradeWeapon(_playerUpgrade.BowWeapon);
                    break;
                case 8:
                    _playerUpgrade.UpgradeWeapon(_playerUpgrade.AuraWeapon);
                    break;
                case 9:
                    _playerUpgrade.UpgradeWeapon(_playerUpgrade.TrapWeapon);
                    break;
                case 10:
                    _playerUpgrade.UpgradeWeapon(_playerUpgrade.SurikenWeapon);
                    break;
            }
        }
        private void CheckWeaponLevels()
        {
            if(_playerUpgrade.FireBallWeapon.CurrentLevel >= 8)
            {
                _allCards.Remove(_fireball);
            }
            if (_playerUpgrade.FrostBoltWeapon.CurrentLevel >= 8)
            {
                _allCards.Remove(_frost);
            }
            if (_playerUpgrade.BowWeapon.CurrentLevel >= 8)
            {
                _allCards.Remove(_bow);
            }
            if (_playerUpgrade.AuraWeapon.CurrentLevel >= 8)
            {
                _allCards.Remove(_aura);
            }
            if (_playerUpgrade.TrapWeapon.CurrentLevel >= 8)
            {
                _allCards.Remove(_trap);
            }
            if (_playerUpgrade.SurikenWeapon.CurrentLevel >= 8)
            {
                _allCards.Remove(_suriken);
            }
        }
        public void GetRandomCard()
        {
            while(_cardsInPool.Count < 3)
            {
                CardHolder randomCard = RandomCard();
                if (randomCard.gameObject.activeSelf)
                {
                    continue;
                }
                _cardsInPool.Add(randomCard);
                randomCard.gameObject.SetActive(true);
            }
        }

        private void ClearPool()
        {
            _cardsInPool.Clear();
            for (int i = 0;  i < _cardsInPool.Count; i++)
            {
                _cardsInPool[i].gameObject.SetActive(false);
            }
        }

        private CardHolder RandomCard()
        {
           return _allCards[Random.Range(0, _allCards.Count)];
        }
        [Inject] private void Construct(PlayerUpgrade playerUpgrade, GamePause gamePause)
        {
            _playerUpgrade = playerUpgrade;
            _gamePause = gamePause;
        }
    }
}