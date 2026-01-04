using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Threading;

namespace M3.Printing.Receipt
{
  public class Process_Printing
  {
    public double DiscountAmount { get; set; } = 0;
    public Process_Printing()
    {
    }

    private const int PRINT_SLEEP_TIME = 500;

    public static string GetStatusDisplay(int anOrderStatus)
    {
      Ref_Order_Status status = (Ref_Order_Status)anOrderStatus;
      switch (status)
      {
        case Ref_Order_Status.FinishPayment:
          return "Paid";
        case Ref_Order_Status.NotPaid:
          return "Not Paid";
        case Ref_Order_Status.Placed:
          return "Order Placed";
        case Ref_Order_Status.Ready:
          return "Ready";
        case Ref_Order_Status.Void:
          return "Void";
        case Ref_Order_Status.Refunded:
          return "Refunded";
        case Ref_Order_Status.Scheduled:
          return "Scheduled";
        default:
          return "Undefined";
      }
    }

    //private static Dictionary<string, int> fPrinterNameCount;
    //private static Dictionary<string, object> fPrinterNameLock;
    //private static object fPinterLock;

    //static Process_Printing()
    //{
    //  fPrinterNameCount = new Dictionary<string, int>();
    //  fPrinterNameLock = new Dictionary<string, object>();
    //  fPinterLock = new object();
    //}

    //public static bool CanPrint(string aPrinterName)
    //{
    //  if (!fPrinterNameCount.ContainsKey(aPrinterName))
    //  {
    //    lock (fPinterLock)
    //    {
    //      fPrinterNameCount[aPrinterName] = 0;
    //      fPrinterNameLock[aPrinterName] = new object();
    //    }
    //  }

    //  while (true)
    //  {
    //    if (fPrinterNameCount[aPrinterName] == 0)
    //    {
    //      lock (fPrinterNameLock[aPrinterName])
    //      {
    //        fPrinterNameCount[aPrinterName]++;
    //        return true;
    //      }
    //    }

    //    Thread.Sleep(500);
    //  }
    //}

    //public static void NotifyFinishPrint(string aPrinterName)
    //{

    //  lock (fPrinterNameLock[aPrinterName])
    //  {
    //    fPrinterNameCount[aPrinterName]--;
    //  }
    //}

    private DAL_EN_Scheduled_OrderDetails FindScheduledOrder(DAL_EN_OrderDetails anOrderDetails)
    {
      using (DalHarness harness = new DalHarness())
      {
        DAL_EN_Scheduled_OrderDetails schedule = new DAL_EN_Scheduled_OrderDetails();
        schedule.ID_ORDER.Value = anOrderDetails.Key;
        harness.Read(schedule);

        return schedule;
      }
    }

    public void PrintForCook(List<PrintInfo> ordersPrinted, DAL_EN_OrderDetails anOrderDetails, DAL_EN_Comments aComments)
    {
      try
      {
        //ErrorLog.LogMessage("Started printing for PrintForCook");
        Print_Orders_for_Cook cookPrint = new Print_Orders_for_Cook();
        if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Schedule)
        {
          DAL_EN_Scheduled_OrderDetails schedule = FindScheduledOrder(anOrderDetails);
          cookPrint.ScheduledOrderDetails = schedule;
        }

        cookPrint.OrderDetails = anOrderDetails;
        cookPrint.OrderNumber = anOrderDetails.ID.Value;
        cookPrint.OrderList = ordersPrinted;
        cookPrint.Status = (Ref_Order_Status)anOrderDetails.STATUS.Value;
        cookPrint.OrderType = (Ref_Order_Type)anOrderDetails.ID_ORDER_TYPE.Value;
        if (cookPrint.OrderType == Ref_Order_Type.Delievery)
        {
          cookPrint.SelectedDelivery = DeliveryManager.GetDelivery(anOrderDetails.DELIVERY_TYPE.Value);
          cookPrint.DeliveryNumber = anOrderDetails.DELIVERY_ID.Value;
        }
        if (aComments != null)
        {
          cookPrint.Comments = aComments.MESSAGE.Value;
        }

        if (!cookPrint.HasPrinterbleItems())
          return;


        using (PrintDocument pd = new PrintDocument())
        {
          pd.PrinterSettings.PrinterName = cookPrint.GetPrinterName();
          //if (CanPrint(pd.PrinterSettings.PrinterName))
          //{
          pd.PrintPage += new PrintPageEventHandler(cookPrint.Print);
          // Print the document.
          PrintStatus pStatus = new PrintStatus();
          pd.EndPrint += pStatus.NotifyFinish;
          pd.Print();

          Thread.Sleep(PRINT_SLEEP_TIME);
          //}

          //ErrorLog.LogMessage("Finished printing for PrintForCook");
        }

        //pd.Dispose();
      }
      catch (Exception e)
      {
        M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
      }
    }

    public class PrintStatus
    {
      public bool IsFinished { get; set; }

      public void NotifyFinish(object sender, PrintEventArgs e)
      {
        IsFinished = true;
      }
    }


    public void PrintForManagement(List<PrintInfo> ordersPrinted, DAL_EN_OrderDetails anOrderDetails, DAL_EN_Comments aComments)
    {
      try
      {
        Printing_ReceiptManagerment ManagePrint = new Printing_ReceiptManagerment();

        ManagePrint.OrderDetails = anOrderDetails;
        ManagePrint.OrderNumber = anOrderDetails.ID.Value;
        ManagePrint.OrderList = ordersPrinted;
        ManagePrint.DiscountAmount = DiscountAmount;
        if (!anOrderDetails.ID_ORDER_TYPE.IsNull)
        {
          ManagePrint.OrderType = (Ref_Order_Type)anOrderDetails.ID_ORDER_TYPE.Value;
        }
        if (ManagePrint.OrderType == Ref_Order_Type.Delievery && !anOrderDetails.DELIVERY_TYPE.IsNull)
        {
          ManagePrint.SelectedDelivery = DeliveryManager.GetDelivery(anOrderDetails.DELIVERY_TYPE.Value);
          ManagePrint.DeliveryNumber = anOrderDetails.DELIVERY_ID.Value;
        }
        else if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Schedule)
        {
          DAL_EN_Scheduled_OrderDetails schedule = FindScheduledOrder(anOrderDetails);
          ManagePrint.ScheduledOrderDetails = schedule;
        }
        if (!anOrderDetails.ID_USER.IsNull)
        {
          using (DalHarness harness = new DalHarness())
          {
            DAL_EN_Users userEn = new DAL_EN_Users() { Key = anOrderDetails.ID_USER.Value };
            harness.Read(userEn);

            ManagePrint.ContactNumber = userEn.CONTACT.Value;
          }
        }
        if (aComments != null)
        {
          ManagePrint.Comments = aComments.MESSAGE.Value;
        }


        using (PrintDocument pd = new PrintDocument())
        {
          pd.PrinterSettings.PrinterName = ManagePrint.GetPrinterName();
          //if (CanPrint(pd.PrinterSettings.PrinterName))
          //{
          pd.PrintPage += new PrintPageEventHandler(ManagePrint.Print);
          // Print the document.
          PrintStatus pStatus = new PrintStatus();
          pd.EndPrint += pStatus.NotifyFinish;
          pd.Print();

          //}
        }
      }
      catch (Exception e)
      {
        M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
      }
    }


    public void PrintForCustomer(List<PrintInfo> ordersPrinted, DAL_EN_OrderDetails anOrderDetails)
    {
      try
      {
        Printing_Receipt customerPrint = new Printing_Receipt();
        if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Schedule)
        {
          DAL_EN_Scheduled_OrderDetails schedule = FindScheduledOrder(anOrderDetails);
          customerPrint.OrderType = Ref_Order_Type.Schedule;
          customerPrint.ScheduledOrderDetails = schedule;
        }
        customerPrint.OrderDetails = anOrderDetails;
        customerPrint.OrderNumber = anOrderDetails.ID.Value;
        customerPrint.OrderList = ordersPrinted;

        using (PrintDocument pd = new PrintDocument())
        {
          pd.PrinterSettings.PrinterName = customerPrint.GetPrinterName();
          //if (CanPrint(pd.PrinterSettings.PrinterName))
          //{
          pd.PrintPage += new PrintPageEventHandler(customerPrint.Print);
          // Print the document.
          PrintStatus pStatus = new PrintStatus();
          pd.EndPrint += pStatus.NotifyFinish;
          pd.Print();

          Thread.Sleep(PRINT_SLEEP_TIME);
          //}
        }
      }
      catch (Exception e)
      {
        M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
      }
    }


    public void PrintSalesSummary(List<DalEntity> printers, Print_SalesSummary.SalesSummaryPrintInfo aSummaryInfo)
    {
      try
      {
        Print_SalesSummary customerPrint = new Print_SalesSummary(aSummaryInfo);


        using (PrintDocument pd = new PrintDocument())
        {
          pd.PrinterSettings.PrinterName = printers.Find(x => x.Key == customerPrint.PrintID).Fields["NAME"].ValueAsString;
          //if (CanPrint(pd.PrinterSettings.PrinterName))
          //{
          pd.PrintPage += new PrintPageEventHandler(customerPrint.Print);
          // Print the document.
          PrintStatus pStatus = new PrintStatus();
          pd.EndPrint += pStatus.NotifyFinish;
          pd.Print();

          Thread.Sleep(PRINT_SLEEP_TIME);
          //}
        }
        //pd.Dispose();
      }
      catch (Exception e)
      {
        M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
      }
    }
  }
}
