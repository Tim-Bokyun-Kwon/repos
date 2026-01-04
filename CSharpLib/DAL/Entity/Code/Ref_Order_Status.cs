using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Entity
{
  public enum Ref_Order_Status
  {
    Placed = 0,
    Ready = 1,
    FinishPayment = 2,
    Void = 3,
    NotPaid = 4,
    Refunded = 5,
    Canceled = 6,
    Scheduled = 7,
    Processed = 8
  }
}
