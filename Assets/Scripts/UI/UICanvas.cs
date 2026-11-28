using UnityEngine;

namespace UI
{
    /// <summary>
    ///     A preserved canvas for common UI instantiation.
    /// </summary>
    public class UICanvas : MonoBehaviour
    {
        public static UICanvas Instance { get; private set; }

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}