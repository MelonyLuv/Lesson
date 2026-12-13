using System.Collections;
using UnityEngine;
using Player;
using Zenject;
using Assets.Scripts.GameCore.Pool;
using Assets.Scripts.GameCore;

namespace Assets.Scripts.Enemy
{
    public class EnemySpawner : MonoBehaviour, IActivate
    {

        [SerializeField] private float _timeToSpawn;
        [SerializeField] private Transform _minPos, _maxPos;
        [SerializeField] private Transform _enemyContainer;
        private PlayerMovement _playerMovement;
        private WaitForSeconds _interval;
        private Coroutine _spawnCoroutine;
        private GetRandomSpawnPoint _randomSpawnPoint;
        [SerializeField] private ObjectPool _enemyPool;

        private void Start() => _interval = new WaitForSeconds(_timeToSpawn);

        public void Activate()
        {
            _spawnCoroutine = StartCoroutine(Spawn());
        }

        public void Deactivate()
        {
            if (_spawnCoroutine != null)
            {
                StopCoroutine(_spawnCoroutine);
            }
        }

        private IEnumerator Spawn()
        {
            while (true)
            {
                transform.position = _playerMovement.transform.position;
                GameObject enemy = _enemyPool.GetFromPool();
                enemy.transform.SetParent(_enemyContainer);
                enemy.transform.position =_randomSpawnPoint.GetRandomPoint(_minPos, _maxPos);

                yield return _interval;
            }
        }


        [Inject]
         private void Construct(GetRandomSpawnPoint getRandomSpawnPoint, PlayerMovement playerMovement)
        {
            _randomSpawnPoint = getRandomSpawnPoint;
            _playerMovement = playerMovement;
        }
    }
}