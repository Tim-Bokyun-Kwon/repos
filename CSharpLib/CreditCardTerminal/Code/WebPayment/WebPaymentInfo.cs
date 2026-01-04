using M3.Dal.Entity;
using System.Collections.Generic;

namespace M3.API.M3P.Payment
{
    public class WebPaymentInfo
    {
        public int menuKey { get; set; }

        public int count { get; set; }

        public int catId { get; set; }

        public int[] optionsSelected { get; set; }
    }

    public class WebPaymentProfile
    {
        public string LocationId { get; set; }
        public string SourceId { get; set; }
        public string StoreId { get; set; }
        public double Amount { get; set; }
        public double requestedStoreCreditAmount { get; set; } = 0;
        public double Tips { get; set; } = 0;

        public string UserKey { get; set; } = DalConst.KEY_UNDEFINED.ToString();
        public string FName { get; set; }
        public string LName { get; set; }
        public string Contact { get; set; }
        public bool IsPayAtStore { get; set; }
        public List<WebPaymentInfo> PaymentProfile { get; set; }
    }

    public class SquarePaymentInfo
    {
        public string LocationId { get; set; }

        public string AccessToken { get; set; }

        public string ApplicationId { get; set; }

        public Square.Environment ProcessEnvironment { get; set; }

        public string StoreId { get; set; }

    }
}
