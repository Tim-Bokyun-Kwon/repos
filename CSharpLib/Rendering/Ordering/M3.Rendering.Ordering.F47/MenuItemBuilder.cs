using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace M3.Rendering.Ordering
{
  public class MenuItemBuilder
  {
    private DalHarness rHarness;
    private ObjectCache fCache = MemoryCache.Default;
    //private Ref_Order_Type fOrderType { get; set; }
    //public Ref_Deliverty_Type? DeliveryType { get; set; }
    private const string MENU_ITEM_CACHE_KEY = "MENU_ITEM_CACHE_KEY";

    public MenuItemBuilder(DalHarness aHarness, Ref_Order_Type anOrderType)
    {
      rHarness = aHarness;
      //fOrderType = anOrderType;
    }

    private Dictionary<int, List<DAL_EN_Menu>> RetriveMenu(string anOrderType, Ref_Deliverty_Type? aDeliveryType, List<DalEntity> anAllMenuItems)
    {
      Dictionary<int, List<DAL_EN_Menu>> result = new Dictionary<int, List<DAL_EN_Menu>>();
      foreach (DalEntity en in anAllMenuItems)
      {
        DAL_EN_Menu mu = en.Clone() as DAL_EN_Menu;
        if (!result.ContainsKey(mu.ID_CAT.Value))
        {
          result[mu.ID_CAT.Value] = new List<DAL_EN_Menu>();
        }

        if (anOrderType == Ref_Order_Type.Delievery.ToString() && aDeliveryType.HasValue)
        {
          List<FilterOption> filters = new List<FilterOption>();
          DAL_EN_Delivery_Price delPrice = new DAL_EN_Delivery_Price() { ParentKey = mu.PKEY.Value };
          FilterOption deltypeFilter = new FilterOption();
          deltypeFilter.Field = delPrice.DeliveryType;
          deltypeFilter.Field.ValueAsString = ((int)aDeliveryType.Value).ToString();
          deltypeFilter.OPBefore = FieldOperator.And;
          deltypeFilter.Operator = FieldOperator.Equal;
          filters.Add(deltypeFilter);
          List<DalEntity> delPrices = rHarness.ReadEntities(delPrice, filters);
          if (delPrices.Count > 0)
          {
            DAL_EN_Delivery_Price price = delPrices[0] as DAL_EN_Delivery_Price;
            mu.PRICE = price.PRICE;
          }
        }
        result[mu.ID_CAT.Value].Add(mu);
      }

      return result;
    }

    private void RetrievingMenuItems()
    {
      List<DalEntity> allMenu = rHarness.ReadEntities(new DAL_EN_Menu(), null);
      Dictionary<string, Dictionary<int, List<DAL_EN_Menu>>> catMenu = new Dictionary<string, Dictionary<int, List<DAL_EN_Menu>>>();
      foreach (string orderType in Enum.GetNames(typeof(Ref_Order_Type)))
      {
        if (orderType == Ref_Order_Type.None.ToString())
          continue;

        string orderLookupKey = string.Empty;
        if (orderType == Ref_Order_Type.Delievery.ToString())
        {
          foreach (string deleiveryType in Enum.GetNames(typeof(Ref_Deliverty_Type)))
          {
            orderLookupKey = GETCACHE_KEY(orderType, deleiveryType);

            Ref_Deliverty_Type delType;
            if (Enum.TryParse(deleiveryType, out delType))
            {
              Dictionary<int, List<DAL_EN_Menu>> delMenuItems = RetriveMenu(orderType, delType, allMenu);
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


    private string GETCACHE_KEY(string anOrderType, string aDelType)
    {
      return string.Format("{0}_{1}_{2}", MENU_ITEM_CACHE_KEY, anOrderType, aDelType);
    }

    public List<DAL_EN_Menu> GenMenuItem(int aCatId, Ref_Order_Type anOrderType, Ref_Deliverty_Type? aDeliveryType)
    {
      if (!fCache.Contains(MENU_ITEM_CACHE_KEY))
      {
        RetrievingMenuItems();
      }

      string lookupKey = GETCACHE_KEY(anOrderType.ToString(), aDeliveryType.HasValue ? aDeliveryType.ToString() : string.Empty);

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
