using M3.Dal.Entity;
using System.Collections.Generic;

namespace M3.Rendering.Ordering
{
    public class SalesSummaryInfo
    {
        public double SalesTotal = 0;
        public double CashTotal = 0;
        public double HSTTotal = 0;
        public double CrediFee = 0;
        public double TipB = 0;
        public double TipA = 0;
        public Dictionary<string, double> DeliverySalesLookup;
        public Dictionary<string, double> DeliveryFeeLookup;
        public List<DAL_EN_Order_Item> AllItems;
        public List<DAL_EN_OrderDetails> OrdersForSaveFile;
        public Dictionary<int, List<DAL_EN_Payment>> PaymentsLookup;
        public Dictionary<int, List<DAL_EN_Transaction_Fee>> TransactionsLookup;
    }
}
