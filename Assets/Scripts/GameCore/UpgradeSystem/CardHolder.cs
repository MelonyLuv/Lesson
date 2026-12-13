using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Assets.Scripts.GameCore.UpgradeSystem
{
    public class CardHolder : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _discriptionText;
        [SerializeField] private UpgradeCard _upgradeCard;
        [SerializeField] private Image _icon;
        private int _id;

        private UpgradeWindow _upgradeWindow;

        private void Start()
        {
            _nameText.text = _upgradeCard.Name;
            _icon.sprite = _upgradeCard.Icon;
            _discriptionText.text = _upgradeCard.Discription;
            _id = _upgradeCard.Id;

        }

        public void Upgrade()
        {
            _upgradeWindow.Upgrade(_id);
        }

        [Inject] private void Construct(UpgradeWindow upgradeWindow) => _upgradeWindow = upgradeWindow;
    }
}