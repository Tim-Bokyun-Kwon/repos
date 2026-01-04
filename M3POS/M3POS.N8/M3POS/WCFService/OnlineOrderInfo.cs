using M3.Dal.Entity;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace M3.WCF.ProcessOnlineRequests
{
    [DataContract]
    public class OnlineOrderInfo
    {
        [DataMember]
        public int UserKey { get; set; }

        [DataMember]
        public int OrderKey { get; set; }

        [DataMember]
        public OrderDetailInfo[] OrderDetails { get; set; }

        [DataMember]
        public Ref_Order_Status Order_Status { get; set; }

        [DataMember]
        public DateTime Date { get; set; }

        [DataMember]
        public PaymentInfo PayInfo { get; set; }

        [DataMember]
        public string DeliveryID { get; set; }

        [DataMember]
        public string GeneralComments { get; set; }
    }
}
