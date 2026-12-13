using System.Collections;
using TMPro;
using UnityEngine;
using Zenject;
using Assets.Scripts.DI;

namespace Assets.Scripts.GameCore.LevelSystem
{
    public class GameTimer : MonoBehaviour, IActivate
    {
        [SerializeField] private TMP_Text _gameTimerText;
        private LevelSystem _levelSystem;
        private WaitForSeconds _tick = new WaitForSeconds(1f);
        private Coroutine _timerCoroutine;
        private int _seconds, _minutes;

        public int Minutes => _minutes;

        private IEnumerator Timer()
        {
            while (true)
            {
                _seconds++;
                if(_seconds >= 60) 
                 {
                    _minutes++;
                    _seconds = 0;
                    _levelSystem.OnLevelChange?.Invoke();
                 }
                TimeTextFormat();
                yield return _tick;
            }
        }

        private void Start() => Activate();

        private void TimeTextFormat()
        {
            _gameTimerText.text = $"{_minutes}:{_seconds}";
            if (_seconds < 10 &&  _minutes < 10)
            {
                _gameTimerText.text = $"0{_minutes}:0{_seconds}";
            }
            else if (_seconds < 10)
            {
                _gameTimerText.text = $"{_minutes}:0{_seconds}";
            }
            else if (_minutes < 10)
            {
                _gameTimerText.text = $"0{_minutes}:{_seconds}";
            }
        }

        public void Activate() => _timerCoroutine = StartCoroutine(Timer());

        public void Deactivate()
        {
            if( _timerCoroutine != null )
            {
                StopCoroutine( _timerCoroutine );
            }
        }

        [Inject] private void Construct(LevelSystem levelSystem) => _levelSystem = levelSystem;
    }
}