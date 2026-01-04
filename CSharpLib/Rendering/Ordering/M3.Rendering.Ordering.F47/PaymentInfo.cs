using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Rendering.Ordering
{
  public class PaymentInfo
  {
    public double Amount { get; set; }
    public double Tax { get; set; }
    public double Tips { get; set; }
    private double fTotal = -1;
    public double Total
    {
      get
      {
        if (fTotal == -1)
        {
          fTotal = Amount + Tax + Tips;
        }
        return fTotal;
      }
      set
      {
        fTotal = value;
      }
    }
  }
}
