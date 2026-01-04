using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Delivery.Base
{
  public static class DeliveryManager
  {
    private static Dictionary<string, DeliveryBase> s_AllDeliveries;
    private static Dictionary<int, DeliveryBase> s_AllDeliveriesWithType;

    static DeliveryManager()
    {
      s_AllDeliveries = new Dictionary<string, DeliveryBase>();
      s_AllDeliveriesWithType = new Dictionary<int, DeliveryBase>();
    }

    public static void RegisterDelivery(DeliveryBase delivery)
    {
      if (delivery == null)
        return;

      if (s_AllDeliveries.ContainsKey(delivery.ID))
        throw new Exception($"Duplicate Id({delivery.ID})");

      s_AllDeliveries[delivery.ID] = delivery;
      s_AllDeliveriesWithType[delivery.TypeValue] = delivery;
    }

    public static DeliveryBase GetDelivery(string id)
    {
      if (s_AllDeliveries.ContainsKey(id))
        return s_AllDeliveries[id].Clone();

      return null;
    }

    public static DeliveryBase GetDelivery(int TypeValue)
    {
      if (s_AllDeliveriesWithType.ContainsKey(TypeValue))
        return s_AllDeliveriesWithType[TypeValue];

      return null;
    }

    public static DeliveryBase GetDefault()
    {
      return s_AllDeliveries.Values.First();
    }

    public static IEnumerable<string> GetAllKeys()
    {
      return s_AllDeliveries.Keys;
    }
  }
}
