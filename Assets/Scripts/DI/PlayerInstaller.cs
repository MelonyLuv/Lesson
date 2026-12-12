using Zenject;
using Player;
using UnityEngine;
using Assets.Scripts.Player.Weapon.Suriken;
using Assets.Scripts.Player.Weapon.FrostBolt;
using Assets.Scripts.Player.Weapon.Trap;
using Assets.Scripts.Player.Weapon.Bow;

public class PlayerInstaller: MonoInstaller
{
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private SurikenWeapon _surikenWeapon;
    [SerializeField] private FrostBoltWeapon _frostBoltWeapon;
    [SerializeField] private TrapWeapon _trapWeapon;
    [SerializeField] private BowWeapon _bowWeapon;
    public override void InstallBindings()
    {
        Container.Bind<PlayerMovement>().FromInstance(_playerMovement).AsSingle().NonLazy();
        Container.Bind<PlayerHealth>().FromInstance(_playerHealth).AsSingle().NonLazy();
        Container.Bind<SurikenWeapon>().FromInstance(_surikenWeapon).AsSingle().NonLazy();
        Container.Bind<FrostBoltWeapon>().FromInstance(_frostBoltWeapon).AsSingle().NonLazy();
        Container.Bind<TrapWeapon>().FromInstance(_trapWeapon).AsSingle().NonLazy();
        Container.Bind<BowWeapon>().FromInstance(_bowWeapon).AsSingle().NonLazy();
    }
}
