using System.Collections;
using UnityEngine;

namespace Assets.Scripts.GameCore.UpgradeSystem
{
    [CreateAssetMenu(fileName = "UpgradeCard", menuName = "ScriptableObject/Upgrade")]
    public class UpgradeCard : ScriptableObject
    {
        [Header("Values")]
        [SerializeField] private string _name;
        [SerializeField] private string _discription;
        [SerializeField] private Sprite _icon;
        [SerializeField] private int _id;

        public string Name => _name;
        public string Discription => _discription;
        public int Id => _id;
        public Sprite Icon => _icon;
        
    }
}