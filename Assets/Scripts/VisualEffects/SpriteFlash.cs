using System.Collections;
using UnityEngine;

namespace VisualEffects
{
    /// <summary>
    ///     Briefly tints a sprite towards <see cref="flashColor"/> using the flash sprite shader,
    ///     independently of the renderer's own color, and restores it afterwards.
    /// </summary>
    public class SpriteFlash : MonoBehaviour
    {
        private static readonly int FlashColorId = Shader.PropertyToID("_FlashColor");
        private static readonly int FlashAmountId = Shader.PropertyToID("_FlashAmount");

        [SerializeField] private SpriteRenderer target;
        [SerializeField] private Color flashColor = Color.white;
        [Range(0f, 1f)] [SerializeField] private float strength = 1f;
        [SerializeField] private float duration = 0.12f;
        [SerializeField] private AnimationCurve ease =
            new(new Keyframe(0f, 0f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f));

        private Coroutine _routine;
        private MaterialPropertyBlock _block;

        public void Play()
        {
            if (!isActiveAndEnabled || target == null) return;

            if (_routine != null) StopCoroutine(_routine);

            _block ??= new MaterialPropertyBlock();
            _routine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                var amount = ease.Evaluate(Mathf.Clamp01(elapsed / duration)) * strength;
                SetAmount(amount);
                yield return null;
            }

            SetAmount(0f);
            _routine = null;
        }

        private void OnDisable()
        {
            if (_routine == null) return;

            StopCoroutine(_routine);
            _routine = null;
            SetAmount(0f);
        }

        private void SetAmount(float amount)
        {
            if (target == null) return;

            _block ??= new MaterialPropertyBlock();
            target.GetPropertyBlock(_block);
            _block.SetColor(FlashColorId, flashColor);
            _block.SetFloat(FlashAmountId, amount);
            target.SetPropertyBlock(_block);
        }
    }
}
