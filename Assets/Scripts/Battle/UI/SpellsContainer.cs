using Battle.Units;
using Other;
using UI.MessageWindows;
using UnityEngine;
using UnityEngine.UI;

namespace Battle.UI
{
    public class SpellsContainer : MonoBehaviour
    {
        public void Start()
        {
            var player = Player.Instance;
            if (player == null) return;

            var spellButtons = GetComponentsInChildren<Button>();
            for (var i = 0;
                 i < player.spells.Count && i < Player.MaxSpells &&
                 i < spellButtons.Length;
                 i++)
            {
                var button = spellButtons[i];
                var spell = player.spells[i];
                var objectWithInfo =
                    button.GetComponent<InfoObject>(); // btn must have this component
                if (objectWithInfo != null)
                {
                    objectWithInfo.text = spell.Description;
                    objectWithInfo.actAfterTime = true;
                }

                button.InitButton(spell.PlayerCast,
                    spell.Title + " " + spell.useCost);
            }
        }
    }
}