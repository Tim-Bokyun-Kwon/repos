using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Data;

namespace M3.Rendering.Ordering
{
  public class DBL_SalesSummary
  {
    public DBL_SalesSummary()
    {
    }

    public DataTable GetPayments(DateTime aStart, DateTime anEnd)
    {
      using (DalHarness harness = new DalHarness())
      {
        string query = string.Format(@"
select OrderDetails.PKEY as orderDetailsKey, OrderDetails.ID, OrderDetails.DATE, Payment.AMOUNT, Payment.PaymentID, OrderDetails.STATUS 
from OrderDetails
inner join Payment on OrderDetails.PKEY = Payment.ID_ORDER and Payment.PaymentID is not null and Payment.PaymentID <> ''
where (OrderDetails.STATUS =  {2} or OrderDetails.STATUS =  {3}) and OrderDetails.DATE >= '{0}' and OrderDetails.DATE<= '{1}'", aStart, anEnd, (int)Ref_Order_Status.FinishPayment, (int)Ref_Order_Status.Refunded);

        return harness.Execute(query);
      }
    }
  }
}
