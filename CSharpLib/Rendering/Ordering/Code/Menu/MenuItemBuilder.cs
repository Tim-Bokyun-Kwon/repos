using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using System;
using System.Collections.Generic;
using System.Runtime.Caching;

namespace M3.Rendering.Ordering
{
  public class MenuItemBuilder
  {
    private static ObjectCache fCache = MemoryCache.Default;
    //private Ref_Order_Type fOrderType { get; set; }
    //public Ref_Deliverty_Type? DeliveryType { get; set; }
    private const string MENU_ITEM_CACHE_KEY = "MENU_ITEM_CACHE_KEY";

    public MenuItemBuilder(Ref_Order_Type anOrderType)
    {
      //fOrderType = anOrderType;
    }

    public static void ClearMenuItemsCached()
    {
      fCache.Remove(MENU_ITEM_CACHE_KEY);
    }

    private Dictionary<int, List<DAL_EN_Menu>> RetriveMenu(string anOrderType, int? aDeliveryTypeValue, List<DalEntity> anAllMenuItems)
    {
      Dictionary<int, List<DAL_EN_Menu>> result = new Dictionary<int, List<DAL_EN_Menu>>();
      using (DalHarness harness = new DalHarness())
      {
        foreach (DalEntity en in anAllMenuItems)
        {
          DAL_EN_Menu mu = en.Clone() as DAL_EN_Menu;
          if (!result.ContainsKey(mu.ID_CAT.Value))
          {
            result[mu.ID_CAT.Value] = new List<DAL_EN_Menu>();
          }

          if (anOrderType == Ref_Order_Type.Delievery.ToString() && aDeliveryTypeValue.HasValue)
          {
            List<FilterOption> filters = new List<FilterOption>();
            DAL_EN_Delivery_Price delPrice = new DAL_EN_Delivery_Price() { ParentKey = mu.PKEY.Value };
            FilterOption deltypeFilter = new FilterOption();
            deltypeFilter.Field = delPrice.DeliveryType;
            deltypeFilter.Field.ValueAsString = ((int)aDeliveryTypeValue.Value).ToString();
            deltypeFilter.OPBefore = FieldOperator.And;
            deltypeFilter.Operator = FieldOperator.Equal;
            filters.Add(deltypeFilter);
            List<DalEntity> delPrices = harness.ReadEntities(delPrice, filters);
            if (delPrices.Count > 0)
            {
              DAL_EN_Delivery_Price price = delPrices[0] as DAL_EN_Delivery_Price;
              mu.PRICE.Value = price.PRICE.Value;
            }
          }
          result[mu.ID_CAT.Value].Add(mu);
        }
      }

      return result;
    }

    private void RetrievingMenuItems()
    {
      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> allMenu = harness.ReadEntities(new DAL_EN_Menu(), null);
        Dictionary<string, Dictionary<int, List<DAL_EN_Menu>>> catMenu = new Dictionary<string, Dictionary<int, List<DAL_EN_Menu>>>();
        foreach (string orderType in Enum.GetNames(typeof(Ref_Order_Type)))
        {
          if (orderType == Ref_Order_Type.None.ToString())
            continue;

          string orderLookupKey = string.Empty;
          if (orderType == Ref_Order_Type.Delievery.ToString())
          {
            foreach (string deleiveryType in DeliveryManager.GetAllKeys())
            {
              orderLookupKey = GETCACHE_KEY(orderType, deleiveryType);

              DeliveryBase delType = DeliveryManager.GetDelivery(deleiveryType);
              if (delType != null)
              {
                Dictionary<int, List<DAL_EN_Menu>> delMenuItems = RetriveMenu(orderType, delType.TypeValue, allMenu);
                catMenu[orderLookupKey] = delMenuItems;
              }
            }
          }
          else
          {
            orderLookupKey = GETCACHE_KEY(orderType, string.Empty);
            Dictionary<int, List<DAL_EN_Menu>> regularMenuItems = RetriveMenu(orderType, null, allMenu);
            catMenu[orderLookupKey] = regularMenuItems;
          }
        }

        fCache[MENU_ITEM_CACHE_KEY] = catMenu;
      }
    }


    private string GETCACHE_KEY(string anOrderType, string aDelType)
    {
      return string.Format("{0}_{1}_{2}", MENU_ITEM_CACHE_KEY, anOrderType, aDelType);
    }

    public List<DAL_EN_Menu> GenMenuItem(int aCatId, Ref_Order_Type anOrderType, string aDeliveryName)
    {
      if (!fCache.Contains(MENU_ITEM_CACHE_KEY))
      {
        RetrievingMenuItems();
      }

      string lookupKey = GETCACHE_KEY(anOrderType.ToString(), aDeliveryName);

      Dictionary<string, Dictionary<int, List<DAL_EN_Menu>>> catMenu = fCache[MENU_ITEM_CACHE_KEY] as Dictionary<string, Dictionary<int, List<DAL_EN_Menu>>>;

      if (catMenu.ContainsKey(lookupKey))
      {
        return catMenu[lookupKey].ContainsKey(aCatId) ? catMenu[lookupKey][aCatId] : new List<DAL_EN_Menu>();
      }
      else
      {
        return new List<DAL_EN_Menu>();
      }
    }
  }
}
