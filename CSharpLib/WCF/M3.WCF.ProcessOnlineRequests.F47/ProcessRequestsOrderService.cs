using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Configuration;

namespace M3.WCF.ProcessOnlineRequests
{
  public class ProcessRequestsOrderService : IRequestsOrder
  {
    static ProcessRequestsOrderService()
    {

      string mode = ConfigurationManager.AppSettings["OperatingMode"];
      int opMode = M3.Dal.Entity.DalConst.KEY_UNDEFINED;
      string sqlConnectionKey = "SQLDBConnection";
      if (int.TryParse(mode, out opMode))
      {
        if (opMode == (int)OperationMode.Debug)
          sqlConnectionKey += "_DebugMode";
        else if (opMode == (int)OperationMode.Remote)
          sqlConnectionKey += "_Remote";
      }
      if (opMode != M3.Dal.Entity.DalConst.KEY_UNDEFINED && Enum.IsDefined(typeof(OperationMode), opMode))
      {
        DalHarness.OPERATION_MODE = (OperationMode)opMode;
      }
      string fConnectionString = ConfigurationManager.ConnectionStrings[sqlConnectionKey].ConnectionString;
      DalHarness.RegisterConnectionString(fConnectionString);
    }

    public string HealthCheck(string aMessage)
    {
      return aMessage;
    }



    public int ProcessOnlineOrder(OnlineOrderInfo anOrderInfo)
    {
      try
      {
        BLP_ProcessRequestedOrder blp = new BLP_ProcessRequestedOrder();

        return blp.ProcessOrder(anOrderInfo);
      }
      catch (Exception e)
      {
        return DalConst.KEY_UNDEFINED;
      }
    }
  }
}
