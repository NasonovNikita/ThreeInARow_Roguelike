using System.Collections.Generic;
using System.Linq;
using Audio;
using Battle.Items;
using Battle.Units;
using Core.Saves;
using Other;
using UnityEngine;

namespace Shop
{
    public class SceneManager : MonoBehaviour
    {
        public static List<Good> Goods = new();
        public static float SalePrice = 0.8f;
        public static bool Entered;

        public void Awake()
        {
            AudioManager.Instance.StopAll();

            GameSave.Save();

            if (Goods.Count == 0)
            {
                Debug.LogError("No goods found. Are they loaded correctly?");
                AudioManager.Instance.Play(AudioEnum.Shop);
                return;
            }

            Tools.InstantiateAll(Goods);

            var goodBoxes = FindObjectsByType<GoodBox>();
            for (var i = 0; i < Goods.Count && i < goodBoxes.Length; i++)
                goodBoxes[i].good = Goods[i];

            if (PlayerHasDiscountCoupon())
                Goods[0].price = (int)(Goods[0].price * SalePrice);

            Entered = false;

            AudioManager.Instance.Play(AudioEnum.Shop);
        }

        private static bool PlayerHasDiscountCoupon() =>
            Player.Data.items is not null &&
            Player.Data.items.Any(item => item is DiscountCoupon);
    }
}
