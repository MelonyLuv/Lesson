using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Zenject;

namespace Assets.Scripts.GameCore.UpdateSystem
{
    public class PlayerUpgrade : MonoBehaviour
    {
        private float _rangeExp = 1.5f;

        public float RangeExp => _rangeExp;
    }
}