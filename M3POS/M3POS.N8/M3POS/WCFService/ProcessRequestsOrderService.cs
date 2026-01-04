using M3.Dal.Entity;
using M3.Devlivery.WebOnline;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace M3.WCF.ProcessOnlineRequests
{
    public class ProcessRequestsOrderService : IRequestsOrder
    {
        public string HealthCheck(string aMessage)
        {
            if (!Delivery_WebOnline.OnlineOrderServiceActive)
                throw new InvalidOperationException("Online order is not activated.");


            return aMessage;
        }



        public int ProcessOnlineOrder(OnlineOrderInfo anOrderInfo)
        {
            if (!Delivery_WebOnline.OnlineOrderServiceActive)
                throw new InvalidOperationException("Online order is not activated.");

            try
            {
                int result = DalConst.KEY_UNDEFINED;
                int userKey = Helper_Users.CreateOrUpdateUsersFromAPI(anOrderInfo.UserKey);

                anOrderInfo.UserKey = userKey;
                BLP_ProcessRequestedOrder blp = new BLP_ProcessRequestedOrder();

                result = blp.ProcessOrder(anOrderInfo);

                var main = (M3POS.MainWindow)System.Windows.Application.Current.MainWindow;

                Dashboard dsh = new Dashboard(main);
                dsh.CurrentOrderType = Ref_Order_Type.Online;
                main.Content = dsh.Render();

                return result;
            }
            catch (Exception e)
            {
                return DalConst.KEY_UNDEFINED;
            }
        }
    }
}
