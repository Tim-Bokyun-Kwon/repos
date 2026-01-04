using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Entity
{
  public enum Ref_Payment_Method : int
  {
    Card = 1,
    Debit = 2,
    Cash = 3,
    Coupon = 4,
    StoreCredit = 5,
    Mileage = 6,
    Gift_Card = 7,
    Discount = 8
  }
}
