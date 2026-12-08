using System.Collections;
using UnityEngine;
using Zenject;
using Assets.Scripts.GameCore;

namespace Assets.Scripts.DI
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<GetRandomSpawnPoint>().FromNew().AsSingle().NonLazy();
        }
       
    }
}