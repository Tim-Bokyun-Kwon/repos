using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class BTN_Ref_Payment_Method: Button
  {
    public DAL_EN_Ref_PaymentMethod Entity;

    public BTN_Ref_Payment_Method(DAL_EN_Ref_PaymentMethod aRefPayment)
    {
      Entity = aRefPayment;

      Content = Entity.DESCRIPTION.Value;
      Height = 45;
    }

  }
}
