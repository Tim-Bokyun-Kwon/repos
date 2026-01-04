using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace M3.Ordering
{
  public class ScheduledOrderInfo
  {
    public DAL_EN_OrderDetails OrderDetails { get; set; }
    public Ref_Order_Status Status = Ref_Order_Status.Scheduled;
    public int ID_USERS { get; set; }
    public DateTime DATE_ISSUED { get; set; }
    public DateTime TARGET_DATE { get; set; }
    public int Mins_Alert_Before { get; set; }
  }

  public class Processor_ScheduledOrder : IDisposable
  {
    private static Dictionary<int, DAL_EN_Scheduled_OrderDetails> fScheduledOrders;
    private static object ScheduleLock;
    private ThreadStart fChildThread;
    private Thread fThread;
    private const int SLEEP_TIME = 60 * 1000;//1 mins

    static Processor_ScheduledOrder()
    {
      fScheduledOrders = new Dictionary<int, DAL_EN_Scheduled_OrderDetails>();
      ScheduleLock = new object();
    }

    private static bool IsQuit = false;


    public void ProcessScheduledOrders()
    {
      while (!IsQuit)
      {
        lock (ScheduleLock)
        {
          int idx = 0;
          while (idx < fScheduledOrders.Count)
          {
            try
            {
              DAL_EN_Scheduled_OrderDetails schdule = fScheduledOrders.Values.ElementAt(idx);
              bool result = DoProcessScheduledOrder(schdule);
              if (result)
              {
                fScheduledOrders.Remove(schdule.Key);
              }
              else
              {
                idx++;
              }
            }
            catch (Exception e)
            {
              idx++;
              ErrorLog.LogError(e);
            }
          }
        }

        Thread.Sleep(SLEEP_TIME);
      }
    }


    private bool DoProcessScheduledOrder(DAL_EN_Scheduled_OrderDetails aScheduledOrder)
    {
      TimeSpan diff = aScheduledOrder.TARGET_DATE.Value - DateTime.Now;

      if (aScheduledOrder.STATUS.Value == (int)Ref_Order_Status.Scheduled && diff.TotalMinutes <= aScheduledOrder.MINS_ALRERT_BEFORE.Value)
      {
        using (DalHarness harness = new DalHarness())
        {
          DalEntity en = harness.Read(new DAL_EN_OrderDetails() { Key = aScheduledOrder.ID_ORDER.Value });
          DAL_EN_OrderDetails orderDetails = en as DAL_EN_OrderDetails;

                    //this could be dangerous since the order can be paid
          orderDetails.DATE.Value = DateTime.Now;
          //orderDetails.STATUS.Value = (int)Ref_Order_Status.NotPaid;

          harness.Update(orderDetails);

          aScheduledOrder.STATUS.Value = (int)Ref_Order_Status.Processed;
          harness.Update(aScheduledOrder);

          DAL_EN_Comments comments = new DAL_EN_Comments();
          comments.ThemeId.Value = DAL_EN_OrderDetails.ThemeId;
          comments.ID_ENTITY.Value = aScheduledOrder.ID_ORDER.Value;
          harness.Read(comments);

          Application.Current.Dispatcher.Invoke((Action)(() =>
          {
            OD_List od = new OD_List(null, null);
            od.ScheduledOrder = aScheduledOrder;
            od.OrderType = Ref_Order_Type.Schedule;
            od.Initialize();
            od.LoadingOrderedItems(orderDetails);
            od.CurrentComment = comments;
            od.PrintOrder(new System.Windows.Controls.Button() { Content = OD_List.BTN_PLACE_ORDER });
          }));
        }

        return true;
      }


      return false;
    }

    public static void RegisterScheduledOrder(DAL_EN_Scheduled_OrderDetails schedule)
    {
      lock (ScheduleLock)
      {
        fScheduledOrders[schedule.Key] = schedule;
      }
    }

    public void InitScheduledOrders()
    {
      using (DalHarness harness = new DalHarness())
      {
        DAL_EN_Scheduled_OrderDetails enOrder = new DAL_EN_Scheduled_OrderDetails();
        List<FilterOption> filters = new List<FilterOption>();

        FilterOption dateOp = new FilterOption() { Field = enOrder.TARGET_DATE.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.GraterThanEqual };
        dateOp.Field.ValueAsString = DateTime.Today.ToString();
        filters.Add(dateOp);

        FilterOption statusFilter = new FilterOption() { Field = enOrder.STATUS.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
        statusFilter.Field.ValueAsString = ((int)Ref_Order_Status.Scheduled).ToString();
        filters.Add(statusFilter);

        List<DalEntity> scheduledOrders = harness.ReadEntities(enOrder, filters);
        foreach (DalEntity en in scheduledOrders)
        {
          DAL_EN_Scheduled_OrderDetails scheduleOrder = en as DAL_EN_Scheduled_OrderDetails;

          bool result = DoProcessScheduledOrder(scheduleOrder);
          lock (ScheduleLock)
          {
            if (!result)
            {
              fScheduledOrders[scheduleOrder.Key] = scheduleOrder;
            }
            else
            {
              fScheduledOrders.Remove(scheduleOrder.Key);
            }
          }
        }
      }
    }

    public void Start()
    {
      InitScheduledOrders();

      fChildThread = new ThreadStart(ProcessScheduledOrders);
      fThread = new Thread(fChildThread);
      fThread.Start();
    }

    public void Dispose()
    {
      try
      {
        IsQuit = true;
        fThread.Abort();
      }
      catch (Exception e)
      {
        e.ToString();
      }
    }
  }
}
