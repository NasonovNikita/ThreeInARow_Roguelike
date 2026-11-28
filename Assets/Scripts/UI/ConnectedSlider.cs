using System;
using Core;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    [RequireComponent(typeof(Slider))]
    public class ConnectedSlider : MonoBehaviour
    {
        public enum Setting
        {
            Volume,
            Difficulty
        }

        [SerializeField] private Setting setting;

        private Slider _slider;

        public void Awake()
        {
            _slider = GetComponent<Slider>();

            if (Globals.Instance == null) return;

            _slider.value = GetValue();
        }

        public void Update()
        {
            if (Globals.Instance == null) return;

            SetValue(_slider.value);
        }

        private float GetValue() =>
            setting switch
            {
                Setting.Volume => Globals.Instance.volume,
                Setting.Difficulty => Globals.Instance.difficulty,
                _ => throw new ArgumentOutOfRangeException()
            };

        private void SetValue(float value)
        {
            switch (setting)
            {
                case Setting.Volume:
                    Globals.Instance.volume = value;
                    break;
                case Setting.Difficulty:
                    Globals.Instance.difficulty = value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
