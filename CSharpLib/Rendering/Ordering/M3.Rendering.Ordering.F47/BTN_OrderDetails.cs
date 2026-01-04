using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class BTN_OrderDetails: Button
  {
    public DAL_EN_OrderDetails OrderDetails;

    public BTN_OrderDetails(DAL_EN_OrderDetails anOrderDetails)
    {
      OrderDetails = anOrderDetails;
    }
  }
}
