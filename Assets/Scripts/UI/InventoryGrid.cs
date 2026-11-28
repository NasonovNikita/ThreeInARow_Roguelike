using System.Collections.Generic;
using Battle.Units;
using Other;
using UnityEngine;

namespace UI
{
    public class InventoryGrid : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryWindow;
        private readonly List<LootItem> _getAble = new();

        public void Awake()
        {
            if (Player.Data != null)
            {
                if (Player.Data.items != null) _getAble.AddRange(Player.Data.items);
                if (Player.Data.spells != null) _getAble.AddRange(Player.Data.spells);
            }

            _getAble.RemoveAll(item => item == null);

            foreach (var item in _getAble) InventoryItem.Create(item, transform);
        }

        public void Close()
        {
            Destroy(inventoryWindow.gameObject);
        }
    }
}