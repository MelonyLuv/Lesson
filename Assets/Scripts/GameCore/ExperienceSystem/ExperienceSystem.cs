using Assets.Scripts.GameCore.UpgradeSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.GameCore.ExperienceSystem
{
    public class ExperienceSystem : MonoBehaviour
    {

        public Action<int> OnExperiencePickUp;

        [SerializeField] private GameObject _upgradeWindow;
        private int _currentExperience, _experienceToUp = 5, _currentLevel = 1;

        public int CurrentExperience => _currentExperience;
        public int ExperienceToUp => _experienceToUp;
        public int CurrentLevel => _currentLevel;

        private void ExperienceAddValue(int value)
        {
            if(value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            _currentExperience += value;

            if(_currentExperience >= _experienceToUp)
            {
                LevelUp();
            }
        }

        private void OnEnable() => OnExperiencePickUp += ExperienceAddValue;

        private void OnDisable()
        {
            OnExperiencePickUp -= ExperienceAddValue;
        }

        private void LevelUp()
        {
            _currentExperience = 0;
            _currentLevel++;
            _upgradeWindow.SetActive(true);
            _upgradeWindow.GetComponent<UpgradeWindow>().GetRandomCard();
            switch (_currentLevel)
            {
                case <= 20:
                    _experienceToUp += 10;
                    break;
                case <= 40:
                    _experienceToUp += 13;
                    break;
                case <= 60:
                    _experienceToUp += 16;
                    break;
            }
        }
    }
}