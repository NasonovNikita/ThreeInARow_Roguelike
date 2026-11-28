using Battle.Units;
using UnityEngine;

namespace Battle.Spells
{
    [CreateAssetMenu(fileName = "MoneyRain", menuName = "Spells/MoneyRain")]
    public class MoneyRain : Spell
    {
        [SerializeField] private int damage;

        public override bool CantCast =>
            BattleFlowManager.CurrentlyTurningUnit is not Player ||
            Player.Data.money < useCost;

        public override string Description =>
            string.Format(descriptionKeyRef.Value, damage);

        protected override void Waste()
        {
            Player.Data.money -= useCost;
        }

        protected override void Action()
        {
            var enemies = UnitBelong.Enemies;
            if (enemies.Count == 0) return;

            for (var i = 0; i < useCost; i++)
            {
                var enemy = enemies[Random.Range(0, enemies.Count)];
                if (enemy == null) continue;

                enemy.TakeDamage(UnitBelong.damage.ApplyDamage(damage));
            }
        }
    }
}