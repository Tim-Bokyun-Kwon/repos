using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class BTN_Ref_Order_Type: Button
  {
    public Ref_Order_Type OrderType;
    
    public BTN_Ref_Order_Type(Ref_Order_Type aType)
    {
      OrderType = aType;
    }
  }
}
