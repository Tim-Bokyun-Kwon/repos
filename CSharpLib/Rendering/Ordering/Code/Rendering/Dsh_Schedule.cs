using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Printing.Receipt;
using M3.Rendering.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
  public class Dsh_Schedule
  {
    //private int MAX_ITEMS_NUMBER = 20;
    private DatePicker fStartPicker;
    private RoutedEventHandler rNew_ClickHandler;
    private ScrollViewer fSCView;
    private StackPanel fPanel;
    private Dictionary<int, DAL_EN_Users> rUserLookup;

    public Dsh_Schedule(RoutedEventHandler aNew_ClickHandler, Dictionary<int, DAL_EN_Users> anUserLookup)
    {
      fPanel = new StackPanel();
      fSCView = new ScrollViewer();
      fSCView.Content = fPanel;
      rNew_ClickHandler = aNew_ClickHandler;
      rUserLookup = anUserLookup;
      fStartPicker = new DatePicker();
      fStartPicker.SelectedDate = DateTime.Today;
      fStartPicker.LayoutTransform = new ScaleTransform(1.5, 1.5);
      fStartPicker.SelectedDateChanged += StartPicker_Changed;
    }

    private void InitPanel()
    {
    }

    private List<GridInfo> CreatInitButtons()
    {
      List<GridInfo> info = new List<GridInfo>();
      if (fStartPicker.Parent != null && fStartPicker.Parent is Grid)
      {
        Grid parent = fStartPicker.Parent as Grid;
        parent.Children.Clear();
      }
      info.Add(new GridInfo() { Component = fStartPicker });

      if (fStartPicker.SelectedDate.Value.CompareTo(DateTime.Today) == 0)
      {
        BTN_Ref_Order_Type newBtn = new BTN_Ref_Order_Type(Dal.Entity.Ref_Order_Type.Schedule);
        newBtn.Content = "New";
        newBtn.FontSize = 15;
        newBtn.Height = ITEM_HEIGHT;
        newBtn.Margin = new Thickness(2);
        newBtn.Click += rNew_ClickHandler;
        newBtn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;

        //subDetails.Children.Add(newBtn);
        info.Add(new GridInfo() { Component = newBtn });
      }

      return info;
    }

    private const int NUMBER_ITEM_ROW = Dashboard.NUMBER_ITEM_ROW;
    private int ITEM_HEIGHT = Dashboard.ITEM_HEIGHT;
    private void DoRendering()
    {
      List<GridInfo> gridInfo = CreatInitButtons();

      using (DalHarness harness = new DalHarness())
      {
        DAL_EN_Scheduled_OrderDetails schedule = new DAL_EN_Scheduled_OrderDetails();
        FilterOption lowFilter = new FilterOption() { Field = schedule.TARGET_DATE.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.GraterThanEqual };
        lowFilter.Field.ValueAsString = fStartPicker.SelectedDate.Value.ToString();
        FilterOption highFilter = new FilterOption() { Field = schedule.TARGET_DATE.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.LessThan };
        highFilter.Field.ValueAsString = fStartPicker.SelectedDate.Value.AddDays(1).ToString();

        List<DalEntity> enSchedules = harness.ReadEntities(schedule, new List<FilterOption>() { lowFilter, highFilter }, new SortOption() { Field = schedule.DATE_ISSUED, Order = SourtOrder.Asc });

        if (enSchedules.Count > 0)
        {
          DAL_EN_OrderDetails order = new DAL_EN_OrderDetails();
          FilterOption lowOrderFilter = new FilterOption() { Field = order.PKEY.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.In };
          lowOrderFilter.Field.ValueAsString = string.Join(",", enSchedules.ConvertAll(x => Convert.ToInt32(x.Fields["ID_ORDER"].ValueAsString)));

          List<DalEntity> enOrders = harness.ReadEntities(new DAL_EN_OrderDetails(), new List<FilterOption>() { lowOrderFilter });
          Dictionary<int, DAL_EN_OrderDetails> OrderLookup = new Dictionary<int, DAL_EN_OrderDetails>();
          foreach (DalEntity enOrder in enOrders)
          {
            DAL_EN_OrderDetails orderDe = enOrder as DAL_EN_OrderDetails;
            OrderLookup[orderDe.Key] = orderDe;
          }

          foreach (DalEntity en in enSchedules)
          {
            DAL_EN_Scheduled_OrderDetails schOrder = en as DAL_EN_Scheduled_OrderDetails;

            if (!OrderLookup.ContainsKey(schOrder.ID_ORDER.Value))
              continue;

            DAL_EN_OrderDetails orderD = OrderLookup[schOrder.ID_ORDER.Value];
            BTN_OrderDetails od = new BTN_OrderDetails(orderD);
            string orderDisplay = string.Format("{0} ({1})", orderD.ID.ValueAsString, Process_Printing.GetStatusDisplay(orderD.STATUS.Value));
            if (orderD.ID_USER.Value != DalConst.KEY_UNDEFINED && rUserLookup.ContainsKey(orderD.ID_USER.Value))
            {
              string contact = rUserLookup[orderD.ID_USER.Value].CONTACT.Value;
              orderDisplay += " " + contact.Substring(contact.Length - 4);
            }
            od.Content = orderDisplay;
            od.Height = ITEM_HEIGHT;
            od.Margin = new Thickness(2);
            //od.Width = 150;
            od.FontSize = 13;
            od.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            od.Background = GenColorByOrderStatus.GetBackGroundColor((Ref_Order_Status)orderD.STATUS.Value);
            od.Click += rNew_ClickHandler;
            //fPanel.Children.Add(od);
            gridInfo.Add(new GridInfo() { Component = od });
            if (gridInfo.Count == NUMBER_ITEM_ROW)
            {
              fPanel.Children.Add(Gen_Grid.RenderGrid(gridInfo));
              gridInfo = new List<GridInfo>();
            }
          }
        }

        if (gridInfo.Count > 0)
        {
          while (gridInfo.Count < NUMBER_ITEM_ROW)
          {
            gridInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "" } });
          }
          fPanel.Children.Add(Gen_Grid.RenderGrid(gridInfo));
        }
      }
    }

    public ScrollViewer CreateSchedulePanel()
    {
      InitPanel();
      DoRendering();

      return fSCView;
    }


    private void StartPicker_Changed(object aSender, RoutedEventArgs events)
    {
      fPanel.Children.Clear();
      InitPanel();
      DoRendering();
    }
  }
}
