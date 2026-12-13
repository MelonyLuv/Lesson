using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Assets.Scripts.GameCore;
using Assets.Scripts.GameCore.UI;
using Assets.Scripts.GameCore.LevelSystem;
using Assets.Scripts.GameCore.ExperienceSystem;
using Assets.Scripts.GameCore.UpdateSystem;
using Assets.Scripts.GameCore.UpgradeSystem;
using Assets.Scripts.GameCore.Pause;


namespace Assets.Scripts.DI
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private DamageTextSpawner _damageTextSpawner;
        [SerializeField] private LevelSystem _levelSystem;
        [SerializeField] private GameTimer _gameTimer;
        [SerializeField] private ExperienceSpawner _experienceSpawner;
        [SerializeField] private PlayerUpgrade _playerUpgrade;
        [SerializeField] private ExperienceSystem _experienceSystem;
        [SerializeField] private UpgradeWindow _upgradeWindow;
        [SerializeField] private GamePause _gamePause;
        public override void InstallBindings()
        {
            Container.Bind<GetRandomSpawnPoint>().FromNew().AsSingle().NonLazy();
            Container.Bind<DamageTextSpawner>().FromInstance(_damageTextSpawner).AsSingle().NonLazy();
            Container.Bind<LevelSystem>().FromInstance(_levelSystem).AsSingle().NonLazy();
            Container.Bind<GameTimer>().FromInstance(_gameTimer).AsSingle().NonLazy();
            Container.Bind<ExperienceSpawner>().FromInstance(_experienceSpawner).AsSingle().NonLazy();
            Container.Bind<PlayerUpgrade>().FromInstance(_playerUpgrade).AsSingle().NonLazy();
            Container.Bind<ExperienceSystem>().FromInstance(_experienceSystem).AsSingle().NonLazy();
            Container.Bind<UpgradeWindow>().FromInstance(_upgradeWindow).AsSingle().NonLazy();
            Container.Bind<GamePause>().FromInstance(_gamePause).AsSingle().NonLazy();
        }
       
    }
}