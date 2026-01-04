using M3.Dal.Entity;
using System.ServiceModel;
//using System.ServiceModel.Web;

namespace M3.WCF.ProcessOnlineRequests
{
    [ServiceContract]
    public interface IRequestsOrder
    {
        [OperationContract]
        //[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json)]
        int ProcessOnlineOrder(OnlineOrderInfo anOrderInfo);


        [OperationContract]
        string HealthCheck(string aMessage);
    }
}
