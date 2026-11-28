using System;
using Battle.Spells;
using Battle.Units;
using Other;
using UI.MessageWindows;
using UnityEngine;
using UnityEngine.UI;

namespace Treasure
{
    /// <summary>
    ///     Contains <see cref="LootItem"/> treasure.
    ///     Adds some logic to obtaining of an item (e.g. spell).
    /// </summary>
    public class TreasureBox : MonoBehaviour
    {
        public LootItem treasure;
        [SerializeField] private Button button;

        public void Start()
        {
            if (treasure == null)
            {
                button.gameObject.SetActive(false);
                return;
            }

            button.InitButton(TryGet, treasure.Title);
            button.GetComponent<InfoObject>().text = treasure.Description;
        }

        public void TryGet()
        {
            if (treasure is Spell spell)
                switch (Player.Data.spells.Count)
                {
                    case > Player.MaxSpells:
                        throw new Exception(
                            $"Player has more then {Player.MaxSpells} spells. He couldn't have them normally");
                    case Player.MaxSpells:
                        SpellGettingWarningWindow.Create(spell, () =>
                        {
                            OnGet();
                            return true;
                        });
                        return;
                }

            treasure.Get();
            OnGet();
        }

        private void OnGet()
        {
            button.GetComponentInChildren<Text>().text = "got";
            button.onClick.RemoveAllListeners();
        }
    }
}