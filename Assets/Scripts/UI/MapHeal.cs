using Battle.Spells;
using Battle.Units;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MapHeal : MonoBehaviour
    {
        private Button _btn;

        public void Awake()
        {
            _btn = GetComponentInChildren<Button>();
        }

        public void Start()
        {
            var spells = Player.Data != null ? Player.Data.spells : null;
            var healing = spells?.Find(spell => spell is Healing);

            if (healing is Healing healingSpell && _btn != null)
            {
                var spell = (Healing)Instantiate(healingSpell);
                _btn.onClick.AddListener(spell.MapCast);
                _btn.GetComponentInChildren<Text>().text =
                    $"{spell.Title} {spell.useCost}";
            }
            else if (_btn != null)
            {
                Destroy(_btn.gameObject);
            }
        }
    }
}