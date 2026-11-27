using UnityEngine;
using VisualEffects;

namespace Battle.Units
{
    /// <summary>
    ///     Plays the configured hit effects when the owning unit takes damage.
    /// </summary>
    public class UnitHitFeedback : MonoBehaviour
    {
        [SerializeField] private Unit unit;
        [SerializeField] private SpriteFlash flash;
        [SerializeField] private SpriteShake shake;

        private void Awake()
        {
            if (unit == null) unit = GetComponent<Unit>();
        }

        private void OnEnable()
        {
            if (unit != null) unit.OnDamaged += Play;
        }

        private void OnDisable()
        {
            if (unit != null) unit.OnDamaged -= Play;
        }

        private void Play()
        {
            if (flash != null) flash.Play();
            if (shake != null) shake.Play();
        }
    }
}
