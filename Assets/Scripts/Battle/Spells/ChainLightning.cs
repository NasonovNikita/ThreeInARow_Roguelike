using System;
using Other;
using UnityEngine;

namespace Battle.Spells
{
    [CreateAssetMenu(fileName = "ChainLightning", menuName = "Spells/ChainLightning")]
    public class ChainLightning : Spell
    {
        [SerializeField] private int dmg;
        [SerializeField] private float rise;

        public override string Description =>
            string.Format(descriptionKeyRef.Value, dmg, Tools.Percents(rise - 1));

        protected override void Action()
        {
            var enemies = UnitBelong.Enemies;
            var nulls = 0;
            for (var i = 0; i < enemies.Count; i++)
            {
                var damage = (int)(dmg * Math.Pow(rise, i - nulls));
                var enemy = enemies[i];
                if (enemy == null)
                {
                    nulls += 1;
                    continue;
                }

                enemy.TakeDamage(damage);
            }
        }
    }
}