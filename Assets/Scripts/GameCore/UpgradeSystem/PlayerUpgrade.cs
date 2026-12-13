using Assets.Scripts.Player.Weapon;
using Assets.Scripts.Player.Weapon.Bow;
using Assets.Scripts.Player.Weapon.FrostBolt;
using Assets.Scripts.Player.Weapon.Suriken;
using Assets.Scripts.Player.Weapon.Trap;
using Player;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;
using static UnityEngine.Rendering.DebugUI;

namespace Assets.Scripts.GameCore.UpdateSystem
{
    public class PlayerUpgrade : MonoBehaviour
    {
        private PlayerHealth _playerHealth;
        private PlayerMovement _playerMovement;
        private FireBallWeapon _fireBallWeapon;
        private AuraWeapon _auraWeapon;
        private FrostBoltWeapon _frostBoltWeapon;
        private SurikenWeapon _surikenWeapon;
        private TrapWeapon _trapWeapon;
        private BowWeapon _bowWeapon;

        public FireBallWeapon FireBallWeapon => _fireBallWeapon;
        public AuraWeapon AuraWeapon => _auraWeapon;
        public FrostBoltWeapon FrostBoltWeapon => _frostBoltWeapon;
        public SurikenWeapon SurikenWeapon => _surikenWeapon;
        public TrapWeapon TrapWeapon => _trapWeapon;
        public BowWeapon BowWeapon => _bowWeapon;

        public float RangeExp {  get; private set; }

        private void Start() => RangeExp = 1.5f;

        public void UpgradeHealth() => _playerHealth.UpgradeHealth();

        public void UpgradeRegeneration() => _playerHealth.UpgradeRegeneration();

        public void UpgradeSpeed() => _playerMovement.UpgradeSpeed();

        public void UpgradeRangeExp() => RangeExp += 1f;

        public void UpgradeWeapon(BaseWeapon target)
        {
            if(target.gameObject.activeSelf)
            {
                target.LevelUp();
            }
            else
            {
                ActivateWeapon(target);
            }

        }

        private void ActivateWeapon(BaseWeapon target) => target.gameObject.SetActive(true);

        [Inject] private void Construct(PlayerHealth playerHealth, PlayerMovement playerMovement, FireBallWeapon fireBallWeapon, AuraWeapon auraWeapon, FrostBoltWeapon frostBoltWeapon, SurikenWeapon surikenWeapon, TrapWeapon trapWeapon, BowWeapon bowWeapon)
        {
            _playerHealth = playerHealth;
            _playerMovement = playerMovement;
            _fireBallWeapon = fireBallWeapon;
            _auraWeapon = auraWeapon;
            _frostBoltWeapon = frostBoltWeapon;
            _surikenWeapon = surikenWeapon;
            _trapWeapon = trapWeapon;
            _bowWeapon  = bowWeapon;
        }
    }
}