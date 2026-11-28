using Battle.UI;
using UnityEngine;

namespace Battle.Items
{
    [CreateAssetMenu(fileName = "LongScythe", menuName = "Items/LongScythe")]
    public class LongScythe : Item
    {
        public override void OnGet()
        {
            PickerManager.SetAllAvailable();
        }
    }
}