using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Delivery.Base
{
  public abstract class DeliveryBase
  {
    public abstract string ID { get; }
    public abstract int TypeValue { get; }

    public string DeliveryNumber { get; set; } = string.Empty;
    protected double m_comissionRate { get; set; } = 0.3;

    double GetComissionRate()
    {
      return m_comissionRate;
    }

    public void RegisterComissionRate(double comissionRate)
    {
      m_comissionRate = comissionRate;
    }

    public override string ToString()
    {
      return ID;
    }

    public abstract DeliveryBase Clone();
  }
}
