using System.Collections;
using UnityEngine;
using TMPro;
using Image = UnityEngine.UI.Image;
using Zenject;

namespace Assets.Scripts.GameCore.ExperienceSystem
{
    public class ExperienceUIUpdater : MonoBehaviour
    {

        [SerializeField] private TextMeshProUGUI _expText;
        [SerializeField] private Image _experienceBar;
        private ExperienceSystem _experienceSystem;

        private void Start()
        {
            _experienceBar.fillAmount= 0f;
            _expText.text = "1 LVL";
        }

        private void OnEnable() => _experienceSystem.OnExperiencePickUp += UpdateExperienceBar;

        private void OnDisable()
        {
            _experienceSystem.OnExperiencePickUp -= UpdateExperienceBar;
        }

        private void UpdateExperienceBar (int experience)
        {
            _experienceBar.fillAmount = (float)_experienceSystem.CurrentExperience / _experienceSystem.ExperienceToUp;
            _experienceBar.fillAmount = Mathf.Clamp01(_experienceBar.fillAmount);
            _expText.text = $"{_experienceSystem.CurrentLevel} LVL";
        }


        [Inject] private void Construct(ExperienceSystem experienceSystem)
        {
            _experienceSystem = experienceSystem;
        }
    }
}