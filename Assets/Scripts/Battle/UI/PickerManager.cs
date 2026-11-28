using System.Linq;
using Battle.Units;
using UnityEngine;
using UnityEngine.UI;

namespace Battle.UI
{
    /// <summary>
    ///     Controls picking enemies as a target in battle.
    /// </summary>
    public class PickerManager : MonoBehaviour
    {
        private static bool[] _allowedToPick = { true, false, true, false, true };

        [SerializeField] private Image aimPrefab;

        private Picker _currentPicker;
        private Image _previousAim;
        public static PickerManager Instance { get; private set; }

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

        public static void SetAllAvailable()
        {
            _allowedToPick = new[] { true, true, true, true, true };
        }

        public void PickNextPossible()
        {
            if (BattleFlowManager.Instance.EnemiesAlive.All(enemy => enemy.Dead))
                return;

            for (var i = 0; i < _allowedToPick.Length; i++)
            {
                if (!PossibleToPick(i)) continue;
                Pick(i);
                break;
            }
        }

        public void Pick(Picker picker)
        {
            if (!PossibleToPick(picker)) return;

            Player.Instance.target = picker.enemy;
            DrawAim(picker.enemy);
            _currentPicker = picker;
        }

        public void OnPickerDestroyed(Picker picker)
        {
            if (_currentPicker == picker) PickNextPossible();
        }

        private void Pick(int index)
        {
            if (!PossibleToPick(index)) return;
            Player.Instance.target = BattleFlowManager.Instance.EnemiesWithNulls[index];
            DrawAim(BattleFlowManager.Instance.EnemiesWithNulls[index]);
            _currentPicker = BattleFlowManager.Instance.EnemiesWithNulls[index]
                .GetComponentInChildren<Picker>();
        }

        private void DrawAim(Component picker)
        {
            if (_previousAim != null) Destroy(_previousAim.gameObject);
            _previousAim = Instantiate(aimPrefab, picker.transform);
        }

        private static bool PossibleToPick(Picker picker)
        {
            var index = BattleFlowManager.Instance.EnemiesWithNulls.IndexOf(picker.enemy);

            return PossibleToPick(index);
        }

        private static bool PossibleToPick(int index)
        {
            var enemies = BattleFlowManager.Instance.EnemiesWithNulls;

            if (index < 0 || index >= enemies.Count ||
                index >= _allowedToPick.Length)
                return false;

            var noOtherOptions = true;
            for (var i = 0; i < _allowedToPick.Length && i < enemies.Count; i++)
                if (_allowedToPick[i] && enemies[i] != null && !enemies[i].Dead)
                    noOtherOptions = false;

            return enemies[index] != null &&
                   !enemies[index].Dead &&
                   (_allowedToPick[index] || noOtherOptions);
        }
    }
}