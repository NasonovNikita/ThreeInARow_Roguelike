using Battle.Units;
using Knot.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    [RequireComponent(typeof(Text))]
    public class StatsView : MonoBehaviour
    {
        [SerializeField] private KnotTextKeyReference hp;
        [SerializeField] private KnotTextKeyReference mana;
        [SerializeField] private KnotTextKeyReference cash;
        private Text _text;

        public void Awake()
        {
            _text = GetComponent<Text>();
        }

        private int _lastHp = int.MinValue;
        private int _lastMana = int.MinValue;
        private int _lastCash = int.MinValue;

        public void Update()
        {
            if (Player.Data == null) return;

            var hpValue = Player.Data.hp.Value;
            var manaValue = Player.Data.mana.Value;
            var cashValue = Player.Data.money;

            if (hpValue == _lastHp && manaValue == _lastMana &&
                cashValue == _lastCash)
                return;

            _lastHp = hpValue;
            _lastMana = manaValue;
            _lastCash = cashValue;

            _text.text =
                $"{hp.Value}/{mana.Value}: {hpValue}/{manaValue}\n" +
                $"{cash.Value}: {cashValue}\n";
        }
    }
}