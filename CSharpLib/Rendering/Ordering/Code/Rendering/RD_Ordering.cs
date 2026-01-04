using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
    public class RD_Ordering
    {
        private Grid fFrame;
        private OD_Menu fMenu;
        private OD_List fOrderedFrame;
        private Window rMain;
        private DAL_EN_CashTrack fCashTrack;
        private Popup fCashInputFrame;
        private TextBox fCashAmount;
        private GenCalcKeyPad fGenkeypad;
        public Ref_Order_Type OrderType = Ref_Order_Type.None;
        private Processor_Updating_Tips fTipsProcessor;

        //public Window Main;

        public RD_Ordering(Window aMainWindoe, Processor_Updating_Tips aTipsProcessor)
        {
            rMain = aMainWindoe;
            fTipsProcessor = aTipsProcessor;
        }

        private void InitCashTrack()
        {
            fCashInputFrame = new Popup();
            fCashInputFrame.Height = 600;
            fCashInputFrame.Width = 300;
            fCashInputFrame.VerticalOffset = rMain.Height / 2 - 300;
            fCashInputFrame.HorizontalOffset = rMain.Width / 2 - 100;
            fCashInputFrame.Placement = PlacementMode.RelativePoint;


            //showing pop up so that user sets startup cash
            DockPanel trackPnl = new DockPanel();
            fCashAmount = new TextBox();
            fCashAmount.Text = "Amount: $0";
            fCashAmount.FontSize = 20;
            fCashAmount.TextAlignment = TextAlignment.Center;
            fCashAmount.IsEnabled = false;
            DockPanel.SetDock(fCashAmount, Dock.Top);
            trackPnl.Children.Add(fCashAmount);

            fGenkeypad = new GenCalcKeyPad();
            fGenkeypad.UpdateAmount += UpdateAmount;
            Grid keypad = fGenkeypad.RenderKeyPad();

            DockPanel.SetDock(keypad, Dock.Bottom);
            trackPnl.Children.Add(keypad);

            Button Finish = new Button();
            Finish.Content = "Finish";
            Finish.Click += CashTrackFinish_Click;
            Finish.Height = 60;

            DockPanel.SetDock(Finish, Dock.Bottom);
            trackPnl.Children.Add(Finish);


            Border border = new Border();
            border.Background = new SolidColorBrush(Colors.White);
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            border.CornerRadius = new CornerRadius(5);
            border.Child = trackPnl;

            fCashInputFrame.Child = border;
            fFrame.IsEnabled = false;
            fCashInputFrame.IsOpen = true;

        }

        private void CashTrackFinish_Click(object sender, RoutedEventArgs e)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_CashTrack track = new DAL_EN_CashTrack();
                track.STARTDATE.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                track.START_CASH.Value = (double)fGenkeypad.CustomAmount;

                harness.Insert(track);
                fOrderedFrame.CashTrack = track;
                fFrame.IsEnabled = true;
                fCashInputFrame.IsOpen = false;
            }
        }

        private void UpdateAmount(double anAmount)
        {
            fCashAmount.Text = string.Format("Amount: ${0}", anAmount);
        }

        private void FindSchedule(DAL_EN_OrderDetails anOrderDetails)
        {
            if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Schedule)
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_Scheduled_OrderDetails schedule = new DAL_EN_Scheduled_OrderDetails();
                    FilterOption op = new FilterOption() { Field = schedule.ID_ORDER, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                    op.Field.ValueAsString = anOrderDetails.PKEY.ValueAsString;

                    DalEntity en = harness.Read(schedule, new List<FilterOption>() { op });
                    fOrderedFrame.ScheduledOrder = schedule;
                }
            }
        }

        public void Initialize(DAL_EN_OrderDetails anOrderDetails, MainOrderingPageRenderHandler aRerenderHandler, GoBackToDashboard aBackToDashboard)
        {
            fFrame = new Grid();
            ColumnDefinition orderedCol = new ColumnDefinition();
            orderedCol.Width = new GridLength(6, GridUnitType.Star);

            ColumnDefinition MenuNameCol = new ColumnDefinition();
            MenuNameCol.Width = new GridLength(6, GridUnitType.Star);


            fFrame.ColumnDefinitions.Add(orderedCol);

            fFrame.ColumnDefinitions.Add(MenuNameCol);

            Border border = new Border();
            border.Background = new SolidColorBrush(Colors.White);
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            border.CornerRadius = new CornerRadius(5);

            fOrderedFrame = new OD_List(rMain, aBackToDashboard);
            fOrderedFrame.MenuInit += InitMenuCat;
            fOrderedFrame.OrderType = OrderType;
            fOrderedFrame.CurrentOrderDetails = anOrderDetails;
            fOrderedFrame.TipsProcessor = fTipsProcessor;
            fOrderedFrame.RerenderHandler += aRerenderHandler;
            fOrderedFrame.Initialize();

            DockPanel orderListPnl = fOrderedFrame.Render();
            FindSchedule(anOrderDetails);

            Grid.SetRow(orderListPnl, 0);
            Grid.SetColumn(orderListPnl, 0);
            border.Child = orderListPnl;
            fFrame.Children.Add(border);
            //fFrame.Children.Add(ol);

            List<FilterOption> filter = new List<FilterOption>();
            FilterOption opdate = new FilterOption();
            fCashTrack = new DAL_EN_CashTrack();
            opdate.Field = fCashTrack.STARTDATE;
            opdate.Field.ValueAsString = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0).ToString();
            opdate.Operator = FieldOperator.Equal;
            opdate.OPBefore = FieldOperator.And;
            filter.Add(opdate);

            using (DalHarness harness = new DalHarness())
            {
                DalEntity trak = harness.Read(fCashTrack, filter);
                if (trak.Key == DalConst.KEY_UNDEFINED)
                {
                    InitCashTrack();
                }
            }

            InitMenuCat(anOrderDetails);
        }


        private void InitMenuCat(DAL_EN_OrderDetails anOrderDetails)
        {
            using (DalHarness harness = new DalHarness())
            {
                fMenu = new OD_Menu(rMain, fOrderedFrame);
                fMenu.RenderOrdering = this;
                fMenu.Initialize(anOrderDetails);
                DockPanel menuItems = fMenu.GetMenuPanel();
                Grid.SetRow(menuItems, 0);
                Grid.SetColumn(menuItems, 1);
                fFrame.Children.Add(menuItems);
                //adding menu category items
                DAL_EN_MenuCategory cat = new DAL_EN_MenuCategory();
                List<DalEntity> allCats = harness.ReadEntities(cat, null);

                foreach (DalEntity category in allCats)
                {
                    DAL_EN_MenuCategory mCat = category as DAL_EN_MenuCategory;
                    if (mCat != null)
                    {
                        AddCat(mCat);
                    }
                }
            }
        }

        public void AddCat(DAL_EN_MenuCategory aCategory)
        {
            fMenu.AddCat(aCategory, fOrderedFrame);
        }

        public Grid Render()
        {
            return fFrame;
        }


        public void LoadingOrderedItems(DAL_EN_OrderDetails anOrderDetails)
        {
            fOrderedFrame.LoadingOrderedItems(anOrderDetails);
        }
    }
}
