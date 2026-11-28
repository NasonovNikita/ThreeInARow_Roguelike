using Battle.Units;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Battle.UI
{
    public class Picker : MonoBehaviour, IPointerClickHandler
    {
        public Enemy enemy;

        public void Start()
        {
            if (enemy == null) return;

            var pickerManager = PickerManager.Instance;

            if (pickerManager != null)
                enemy.OnDied += () => pickerManager.OnPickerDestroyed(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            PickerManager.Instance.Pick(this);
        }
    }
}