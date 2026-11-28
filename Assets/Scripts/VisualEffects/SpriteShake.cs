using System.Collections;
using UnityEngine;

namespace VisualEffects
{
    /// <summary>
    ///     Rotates a transform by a random angle that decays back to zero.
    /// </summary>
    public class SpriteShake : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float duration = 0.15f;
        [SerializeField] private float maxAngle = 10f;
        [SerializeField] private AnimationCurve decay =
            new(new Keyframe(0f, 1f), new Keyframe(1f, 0f));

        private Coroutine _routine;
        private Quaternion _baseRotation;

        public void Play()
        {
            if (!isActiveAndEnabled || target == null) return;

            if (_routine != null) StopCoroutine(_routine);
            else _baseRotation = target.localRotation;

            _routine = StartCoroutine(ShakeRoutine());
        }

        private IEnumerator ShakeRoutine()
        {
            for (var elapsed = 0f;
                 elapsed < duration && target != null;
                 elapsed += Time.unscaledDeltaTime)
            {
                var amount = decay.Evaluate(Mathf.Clamp01(elapsed / duration)) * maxAngle;
                target.localRotation =
                    _baseRotation * Quaternion.Euler(0f, 0f, Random.Range(-amount, amount));
                yield return null;
            }

            if (target != null) target.localRotation = _baseRotation;
            _routine = null;
        }

        private void OnDisable()
        {
            if (_routine == null) return;

            StopCoroutine(_routine);
            _routine = null;

            if (target != null) target.localRotation = _baseRotation;
        }
    }
}
