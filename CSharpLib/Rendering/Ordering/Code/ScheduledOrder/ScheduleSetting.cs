using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;

namespace M3.Ordering.ScheduledOrder
{
  public class ScheduleSetting : Popup
  {
    private Window fMain;
    private DatePicker fTargetDatePicker;
    private TimePicker fTargetTime;
    private ComboBox timeBefore;
    private Border comboBorder;
    private RoutedEventHandler fFinishHandler;
    private StackPanel fPanel;

    public TimePicker TargetTime { get => fTargetTime; }
    public DatePicker TargetDate { get => fTargetDatePicker; }
    private OD_List fOrderFrame;
    private TextBlock fWarning;

    public ScheduleSetting(Window aMain, RoutedEventHandler aFinishHandler, OD_List anOrderFrame)
    {
      fMain = aMain;
      fFinishHandler += aFinishHandler;
      fOrderFrame = anOrderFrame;
      Init();
    }

    private void Init()
    {
      this.Height = 600;
      this.Width = 500;
      this.VerticalOffset = fMain.Height / 2 - 300;
      this.HorizontalOffset = fMain.Width / 2 - 100;
      this.Placement = PlacementMode.RelativePoint;

      Border border = Gen_Border.RenderBorder();
      fPanel = new StackPanel();
      border.Child = fPanel;

      List<GridInfo> pickersInfo = new List<GridInfo>();
      fTargetDatePicker = new DatePicker();
      fTargetDatePicker.LayoutTransform = new ScaleTransform(1.5, 1.5);
      fTargetDatePicker.SelectedDate = fOrderFrame.ScheduledOrder != null ? fOrderFrame.ScheduledOrder.TARGET_DATE.Value : DateTime.Today;
      pickersInfo.Add(new GridInfo() { Component = fTargetDatePicker });
      pickersInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, Height = 30 }, Width = 0.01 });
      Grid date = Gen_Grid.RenderGrid(pickersInfo);
      //date.Height = 30;
      date.Margin = new Thickness() { Bottom = 10 };

      fPanel.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { new GridInfo() { Component = new TextBlock() { Text = "Date", FontSize = 18 } } }));

      fPanel.Children.Add(date);

      fTargetTime = new TimePicker();
      fTargetTime.StartTime = new TimeSpan(0, 0, 0);
      fTargetTime.TimeInterval = new TimeSpan(0, 5, 0); comboBorder = Gen_Border.RenderBorder();
      fTargetTime.Value = DateTime.Now.AddMinutes(30);
      fTargetTime.LayoutTransform = new ScaleTransform(1.5, 1.5);
      timeBefore = new ComboBox();
      timeBefore.ItemsSource = new List<int>() { 5, 10, 15, 20, 25, 30, 40, 50, 60, 90, 120 };
      timeBefore.SelectedItem = 20;
      if (fOrderFrame.ScheduledOrder != null)
      {
        fTargetTime.Value = fOrderFrame.ScheduledOrder.TARGET_DATE.Value;
        timeBefore.SelectedItem = fOrderFrame.ScheduledOrder.MINS_ALRERT_BEFORE.Value;
      }
      List<GridInfo> timeInfo = new List<GridInfo>();
      timeInfo.Add(new GridInfo() { Component = fTargetTime });
      Grid timeGrid = Gen_Grid.RenderGrid(timeInfo);
      fPanel.Children.Add(Gen_Grid.GenEmptyRow(20));
      fPanel.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { new GridInfo() { Component = new TextBlock() { Text = "Time", FontSize = 18 } } }));

      fPanel.Children.Add(timeGrid);

      fPanel.Children.Add(Gen_Grid.GenEmptyRow(20));
      List<GridInfo> orderingInfo = new List<GridInfo>();
      orderingInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Minuets Before :" } });

      comboBorder.Child = timeBefore;
      orderingInfo.Add(new GridInfo() { Component = comboBorder });
      fPanel.Children.Add(Gen_Grid.RenderGrid(orderingInfo));

      fPanel.Children.Add(Gen_Grid.GenEmptyRow(20));
      Button FinishBtn = new Button() { Content = "Finish", FontSize = 18, Margin = new Thickness(5, 0, 5, 0) };
      FinishBtn.Click += Finish_Click;
      GridInfo FinishInfo = new GridInfo() { Component = FinishBtn };

      Button CancelBtn = new Button() { Content = "Cancel", FontSize = 18, Margin = new Thickness(5, 0, 5, 0) };
      CancelBtn.Click += Cancel_Click;
      GridInfo CancelBtnInfo = new GridInfo() { Component = CancelBtn };


      fPanel.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { FinishInfo, CancelBtnInfo }));

      this.Child = border;
    }

    public int CreateOrderDetails(DateTime aScheduledTime)
    {
      BLP_ProcessOrderDetails blp = new BLP_ProcessOrderDetails();

      CreateOrderInfo info = new CreateOrderInfo()
      {
        OrderedItems = fOrderFrame.OrderedItems,
        OrderType = Ref_Order_Type.Schedule,
        Status = Ref_Order_Status.Scheduled,
        PaymentInfo = fOrderFrame.CalcTotal(),
        OrderNumberDate = aScheduledTime
      };
      DAL_EN_OrderDetails orderDetails = blp.CreateOrderDetails(info);
      orderDetails.DATE.Value = aScheduledTime;
      fOrderFrame.CurrentOrderDetails = orderDetails;

      return orderDetails.Key;
    }

    private void SetValues(DAL_EN_Scheduled_OrderDetails aSchedule, DateTime aScheduleTime)
    {
      if (aSchedule == null)
        return;

      aSchedule.DATE_ISSUED.Value = DateTime.Now;
      aSchedule.TARGET_DATE.Value = aScheduleTime;
      int minBefore = 0;
      if (int.TryParse(timeBefore.SelectedItem.ToString(), out minBefore))
      {
        aSchedule.MINS_ALRERT_BEFORE.Value = minBefore;
      }
    }

    private bool ValidateSelection()
    {
      if (!fTargetTime.Value.HasValue)
      {
        fTargetTime.BorderBrush = new SolidColorBrush(Colors.Red);
      }
      else
      {
        TimePicker t = new TimePicker();
        fTargetTime.BorderBrush = t.BorderBrush;
      }

      if (!fTargetDatePicker.SelectedDate.HasValue)
      {
        fTargetDatePicker.BorderBrush = new SolidColorBrush(Colors.Red);
      }
      else
      {
        DatePicker p = new DatePicker();
        fTargetDatePicker.BorderBrush = p.BorderBrush;
      }

      if (timeBefore.SelectedItem == null)
      {
        comboBorder.BorderBrush = new SolidColorBrush(Colors.Red);
      }
      else
      {
        ComboBox c = new ComboBox();
        comboBorder.BorderBrush = c.BorderBrush;
      }

      return fTargetTime.Value.HasValue && fTargetDatePicker.SelectedDate.HasValue && timeBefore.SelectedItem != null;
    }


    public static void UpdateComments(DAL_EN_Scheduled_OrderDetails aSchedule, DAL_EN_Comments aComments)
    {

      if (aComments == null || aSchedule == null)
        return;

      aComments.ThemeId.Value = DAL_EN_OrderDetails.ThemeId;
      aComments.ID_ENTITY.Value = aSchedule.ID_ORDER.Value;
      using (DalHarness harness = new DalHarness())
      {
        if (aComments.Key == DalConst.KEY_UNDEFINED)
        {
          harness.Insert(aComments);
        }
        else
        {
          harness.Update(aComments);
        }
      }
    }


    private void Finish_Click(object sender, RoutedEventArgs e)
    {
      bool isValid = ValidateSelection();
      if (!isValid)
        return;

      BLP_ProcessOrderDetails processor = new BLP_ProcessOrderDetails();
      DateTime scheduleDate = new DateTime(fTargetDatePicker.SelectedDate.Value.Year, fTargetDatePicker.SelectedDate.Value.Month, fTargetDatePicker.SelectedDate.Value.Day,
       fTargetTime.Value.Value.Hour, fTargetTime.Value.Value.Minute, fTargetTime.Value.Value.Second);
      scheduleDate.AddMinutes((int)timeBefore.SelectedItem);

      if (scheduleDate.CompareTo(DateTime.Now) <= 0)
      {
        fTargetDatePicker.BorderBrush = new SolidColorBrush(Colors.Red);
        fTargetTime.BorderBrush = new SolidColorBrush(Colors.Red);
        comboBorder.BorderBrush = new SolidColorBrush(Colors.Red);
        if (fWarning == null)
        {
          fWarning = new TextBlock() { Text = "Scheduled time is earlier than now" };
          fWarning.FontSize = 25;
          fWarning.Foreground = new SolidColorBrush(Colors.Red);
          fPanel.Children.Add(Gen_Grid.GenEmptyRow(15));
          fPanel.Children.Add(fWarning);
        }
        return;
      }

      if (fOrderFrame.ScheduledOrder == null)
      {
        //new schedule
        int orderKey = CreateOrderDetails(scheduleDate);
        if (orderKey != DalConst.KEY_UNDEFINED)
        {
          DAL_EN_Scheduled_OrderDetails schedule = new DAL_EN_Scheduled_OrderDetails();
          schedule.ID_ORDER.Value = orderKey;
          schedule.STATUS.Value = (int)Ref_Order_Status.Scheduled;
          SetValues(schedule, scheduleDate);
          DBL_ScheduledOrder dbLogic = new DBL_ScheduledOrder();
          int maxId = dbLogic.GetMaxScheduleOrderID(scheduleDate);
          if (maxId == DalConst.KEY_UNDEFINED)
          {
            maxId = 1;
          }
          else
          {
            maxId++;
          }
          schedule.ID.Value = maxId;

          using (DalHarness harness = new DalHarness())
          {
            harness.Insert(schedule);
            Processor_ScheduledOrder.RegisterScheduledOrder(schedule);
            fOrderFrame.ScheduledOrder = schedule;
            fOrderFrame.OrderType = Ref_Order_Type.Schedule;
          }
        }
      }
      else
      {
        //existing shedule
        SetValues(fOrderFrame.ScheduledOrder, scheduleDate);
        using (DalHarness harness = new DalHarness())
        {
          harness.Update(fOrderFrame.ScheduledOrder);
          Processor_ScheduledOrder.RegisterScheduledOrder(fOrderFrame.ScheduledOrder);
        }
      }
      UpdateComments(fOrderFrame.ScheduledOrder, fOrderFrame.CurrentComment);

      fFinishHandler?.Invoke(this, null);
      fMain.IsEnabled = true;
      this.IsOpen = false;
    }


    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
      fMain.IsEnabled = true;
      this.IsOpen = false;
    }


    public void Render()
    {
      fMain.IsEnabled = false;
      this.IsOpen = true;
    }
  }
}
