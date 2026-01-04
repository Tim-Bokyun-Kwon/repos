namespace M3.gRPC.ProcessOnlineRequests.N8.Services
{
    public class ProcessOnlineRequestsService
    {
        public string HealthCheck(string aMessage)
        {
            return aMessage;
        }



        public int ProcessOnlineOrder(M3.WCF.ProcessOnlineRequests.OrderDetailInfo anOrderInfo)
        {
            try
            {
                //int result = DalConst.KEY_UNDEFINED;
                //int userKey = Helper_Users.CreateOrUpdateUsersFromAPI(anOrderInfo.UserKey);

                //anOrderInfo.UserKey = userKey;
                //BLP_ProcessRequestedOrder blp = new BLP_ProcessRequestedOrder();

                //result = blp.ProcessOrder(anOrderInfo);

                //var main = (M3POS.MainWindow)System.Windows.Application.Current.MainWindow;

                //Dashboard dsh = new Dashboard(main);
                //dsh.CurrentOrderType = Ref_Order_Type.Online;
                //main.Content = dsh.Render();

                return 1;
            }
            catch (Exception e)
            {
                return 1;
            }
        }
    }
}
