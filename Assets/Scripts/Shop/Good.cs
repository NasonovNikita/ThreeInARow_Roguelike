using System;
using System.Linq;
using Battle.Spells;
using Battle.Units;
using Other;
using UI.MessageWindows;
using UnityEngine;

namespace Shop
{
    /// <summary>
    ///     An item seller. Tries to take player's money and give a <see cref="LootItem"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "Good", menuName = "Good")]
    [Serializable]
    public class Good : ScriptableObject
    {
        [SerializeField] public LootItem target;
        [SerializeField] public int price;

        public void TryBuy(Action onBuy)
        {
            if (Player.Data.money < price) return;

            if (IsOwned(target)) return;

            if (target is Spell spell)
                switch (Player.Data.spells.Count)
                {
                    case > Player.MaxSpells:
                        throw new Exception(
                            $"Player has more then {Player.MaxSpells} spells. He couldn't have them normally");
                    case Player.MaxSpells:
                        SpellGettingWarningWindow.Create(spell, () =>
                        {
                            if (Player.Data.money < price) return false;

                            Player.Data.money -= price;
                            onBuy?.Invoke();
                            return true;
                        });
                        return;
                }

            Buy();
            onBuy?.Invoke();
        }

        private static bool IsOwned(LootItem item) =>
            (Player.Data.items?.Any(owned => owned == item) ?? false) ||
            (Player.Data.spells?.Any(owned => owned == item) ?? false);

        private void Buy()
        {
            Player.Data.money -= price;
            target.Get();
        }
    }
}