using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.Comments;
using M3.Ordering.ScheduledOrder;
using M3.Ordering.StoreCredit;
using M3.TextService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Twilio.Rest.Api.V2010.Account;

namespace M3.Rendering.Ordering
{
    public class OD_Menu
    {
        private DockPanel fFrame;
        private StackPanel fCat;
        private StackPanel fMenuItem;
        private MenuItemBuilder fMIBuilder;
        private Button NotificationService;
        private Window fMain;
        private OD_List rOrderFrame;
        private DeliveryRegisterKeypad fDeliveryKeypad;
        public Button RegisterDeliverNumber;
        public Button Contact;
        public RD_Ordering RenderOrdering;
        public OD_Menu(Window aMain, OD_List anOrderFrame)
        {
            fMain = aMain;
            rOrderFrame = anOrderFrame;
        }


        private const int FEATUR_BUTTON_HEIGHT = 60;

        public void Initialize(DAL_EN_OrderDetails anOrderDetails)
        {
            fMIBuilder = new MenuItemBuilder(rOrderFrame.OrderType);

            fFrame = new DockPanel();
            Grid menuGrid = new Grid();
            ColumnDefinition catCol = new ColumnDefinition();
            catCol.Width = new GridLength(4, GridUnitType.Star);

            ColumnDefinition menuCol = new ColumnDefinition();
            menuCol.Width = new GridLength(8, GridUnitType.Star);

            menuGrid.ColumnDefinitions.Add(catCol);
            menuGrid.ColumnDefinitions.Add(menuCol);

            RowDefinition catRow = new RowDefinition();
            catRow.Height = new GridLength(1, GridUnitType.Star);

            Border catBorder = new Border();
            catBorder.Background = new SolidColorBrush(Colors.LightGray);
            catBorder.BorderThickness = new Thickness(1);
            catBorder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            catBorder.CornerRadius = new CornerRadius(5);

            DockPanel CatPanel = new DockPanel();
            CatPanel.Background = new SolidColorBrush(Colors.White);

            fCat = new StackPanel();
            fCat.Orientation = Orientation.Vertical;
            fCat.Background = new SolidColorBrush(Colors.White);


            DockPanel.SetDock(fCat, Dock.Top);
            CatPanel.Children.Add(fCat);
            Button dsh = new Button();
            dsh.Content = "Main Window";
            dsh.Background = new SolidColorBrush(Colors.Bisque);
            dsh.Click += Dashborad_Click;
            dsh.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            dsh.Height = FEATUR_BUTTON_HEIGHT;
            dsh.Margin = new Thickness(5);

            Button printOrder = new Button() { Content = "Print Order", Height = FEATUR_BUTTON_HEIGHT };
            printOrder.IsEnabled = rOrderFrame.CurrentOrderDetails != null && (rOrderFrame.CurrentOrderDetails.STATUS.Value == (int)Ref_Order_Status.Placed || rOrderFrame.CurrentOrderDetails.STATUS.Value == (int)Ref_Order_Status.FinishPayment || rOrderFrame.CurrentOrderDetails.STATUS.Value == (int)Ref_Order_Status.NotPaid);
            printOrder.Click += PrintOrder_Click;
            printOrder.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            printOrder.Margin = new Thickness(5);

            List<GridInfo> opInfo = new List<GridInfo>();
            opInfo.Add(new GridInfo() { Component = dsh });
            opInfo.Add(new GridInfo() { Component = printOrder });
            Grid opGrid = Gen_Grid.RenderGrid(opInfo);
            DockPanel.SetDock(opGrid, Dock.Bottom);
            CatPanel.Children.Add(opGrid);



            Button voidOrder = new Button() { Content = "Void Order", Height = FEATUR_BUTTON_HEIGHT };
            voidOrder.IsEnabled = rOrderFrame.CurrentOrderDetails != null && rOrderFrame.CurrentOrderDetails.STATUS.Value != DalConst.KEY_UNDEFINED;
            voidOrder.Click += VoidOrder_Click;
            voidOrder.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            voidOrder.Margin = new Thickness(5);

            Button splitBtn = new Button() { Content = "Split Bill Setting", Height = FEATUR_BUTTON_HEIGHT };
            splitBtn.Click += SplitBill_Click;
            splitBtn.IsEnabled = rOrderFrame.CurrentOrderDetails != null && (rOrderFrame.CurrentOrderDetails.STATUS.Value != DalConst.KEY_UNDEFINED && rOrderFrame.CurrentOrderDetails.STATUS.Value != (int)Ref_Order_Status.FinishPayment);
            if (rOrderFrame.OrderedItems.Values.Any(item => StoreCreditManager.IsStoreCreditCategory(item.Menu.ID_CAT.Value)) ||
                StoreCreditManager.HasStoreCreditOrder(rOrderFrame.CurrentOrderDetails.Key))
            {
                splitBtn.IsEnabled = false;
            }

            splitBtn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            splitBtn.Margin = new Thickness(5);


            List<GridInfo> billInfo = new List<GridInfo>();
            billInfo.Add(new GridInfo() { Component = splitBtn });
            billInfo.Add(new GridInfo() { Component = voidOrder });
            Grid billGrid = Gen_Grid.RenderGrid(billInfo);
            DockPanel.SetDock(billGrid, Dock.Bottom);
            CatPanel.Children.Add(billGrid);


            NotificationService = new Button();
            InitNotificationBTN();

            DockPanel.SetDock(NotificationService, Dock.Bottom);
            CatPanel.Children.Add(NotificationService);
            rOrderFrame.NotificationService = NotificationService;

            if (rOrderFrame.OrderType == Ref_Order_Type.Delievery)
            {
                Button RegisterDeliverNumber = new Button();
                RegisterDeliverNumber.Content = "Register Delivery Number";
                RegisterDeliverNumber.FontSize = 15;
                RegisterDeliverNumber.Click += RegisterDeliveryNumber_Click;
                RegisterDeliverNumber.Height = FEATUR_BUTTON_HEIGHT;
                RegisterDeliverNumber.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
                RegisterDeliverNumber.Margin = new Thickness(5);
                RegisterDeliverNumber.Background = new SolidColorBrush(Colors.LightGreen);
                rOrderFrame.RegisterID = RegisterDeliverNumber;

                DockPanel.SetDock(RegisterDeliverNumber, Dock.Bottom);
                CatPanel.Children.Add(RegisterDeliverNumber);
            }

            if ((anOrderDetails != null && anOrderDetails.Key != DalConst.KEY_UNDEFINED) || rOrderFrame.OrderType == Ref_Order_Type.Schedule || rOrderFrame.OrderType == Ref_Order_Type.TakeOut)
            {
                Contact = new Button() { Content = "Contact", Height = FEATUR_BUTTON_HEIGHT };
                Contact.Click += Contact_Click;
                if (rOrderFrame.OrderedItems.Values.Any(item => StoreCreditManager.IsStoreCreditCategory(item.Menu.ID_CAT.Value)))
                {
                    if (string.IsNullOrEmpty(anOrderDetails.ID_USER.ValueAsString))
                    {
                        Contact.Background = new SolidColorBrush(Colors.Red);
                    }
                    else
                    {
                        Contact.Background = new SolidColorBrush(Colors.LightGreen);
                    }
                }
                else
                {
                    Contact.Background = new SolidColorBrush(Colors.LightGreen);
                }
                //Contact.IsEnabled = rOrderFrame.CurrentOrderDetails != null && rOrderFrame.CurrentOrderDetails.Key != DalConst.KEY_UNDEFINED;
                //if (Contact.IsEnabled)
                //{
                //}
                Contact.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
                Contact.Margin = new Thickness(5);

                DockPanel.SetDock(Contact, Dock.Bottom);
                CatPanel.Children.Add(Contact);
            }

            Button setSchedule = new Button();
            setSchedule.Content = rOrderFrame.ScheduledOrder != null ? "Change Schedule" : "Set Schedule";
            setSchedule.Click += SetSchedule_Click;
            setSchedule.Height = FEATUR_BUTTON_HEIGHT;
            setSchedule.IsEnabled = rOrderFrame.OrderType == Ref_Order_Type.Schedule || rOrderFrame.OrderType == Ref_Order_Type.TakeOut;
            setSchedule.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            setSchedule.Margin = new Thickness(5);


            Button addComments = new Button() { Content = "Add Comments", Height = FEATUR_BUTTON_HEIGHT };
            addComments.Click += AddComments_Click;
            addComments.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            addComments.Margin = new Thickness(5);

            List<GridInfo> commentAndScheduleInfo = new List<GridInfo>();
            commentAndScheduleInfo.Add(new GridInfo() { Component = setSchedule });
            commentAndScheduleInfo.Add(new GridInfo() { Component = addComments });
            Grid commentAndScheduleGrid = Gen_Grid.RenderGrid(commentAndScheduleInfo);
            DockPanel.SetDock(commentAndScheduleGrid, Dock.Bottom);
            CatPanel.Children.Add(commentAndScheduleGrid);

            TextBox temp = new TextBox() { BorderThickness = new Thickness(0) };
            DockPanel.SetDock(temp, Dock.Bottom);
            CatPanel.Children.Add(temp);

            catBorder.Child = CatPanel;
            Grid.SetRow(catBorder, 0);
            Grid.SetColumn(catBorder, 0);
            menuGrid.Children.Add(catBorder);

            ScrollViewer sv = new ScrollViewer();
            fMenuItem = new StackPanel();
            fMenuItem.Orientation = Orientation.Vertical;
            sv.Content = fMenuItem;
            Grid.SetRow(sv, 0);
            Grid.SetColumn(sv, 1);
            menuGrid.Children.Add(sv);

            fFrame.Children.Add(menuGrid);
        }

        private void AddComments_Click(object sender, RoutedEventArgs e)
        {
            int key = rOrderFrame.OrderType == Ref_Order_Type.Schedule ? rOrderFrame.ScheduledOrder.Key : rOrderFrame.CurrentOrderDetails.Key;
            CommentsPanel comments = new CommentsPanel(fMain, rOrderFrame, null, aThemeId: DAL_EN_OrderDetails.ThemeId);
            comments.Render();
        }

        private void InitNotificationBTN()
        {
            NotificationService.Content = "Send Message";
            NotificationService.Click += SendMessage_Click;
            NotificationService.FontSize = 15;
            NotificationService.Height = FEATUR_BUTTON_HEIGHT;
            NotificationService.IsEnabled = rOrderFrame.CurrentOrderDetails != null && rOrderFrame.CurrentOrderDetails.ID_USER.Value > 0;
            NotificationService.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            NotificationService.Margin = new Thickness(5);
        }

        private void PrintOrder_Click(object sender, RoutedEventArgs e)
        {
            rOrderFrame.ManagementPrintOrder();
        }

        private void VoidOrder_Click(object sender, RoutedEventArgs e)
        {
            rOrderFrame.VoidOrder();
        }

        private void SplitBill_Click(object sender, RoutedEventArgs e)
        {
            rOrderFrame.CreateOrderDetails();
            SplitBillSetupPanel sp = new SplitBillSetupPanel(rOrderFrame, fMain, Dashborad_Click);
            sp.Render();
        }

        private void Dashborad_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dsh = new Dashboard(fMain);
            dsh.CurrentOrderType = rOrderFrame.OrderType;
            fMain.Content = dsh.Render();
        }

        private UserRegisterLookupPanel UserRegisterPanel;
        private void Contact_Click(object sender, RoutedEventArgs e)
        {
            UserRegisterPanel = new UserRegisterLookupPanel(Finish_RegUser_Click, Cancel_RegUser_Click, rOrderFrame.CurrentOrderDetails);
            UserRegisterPanel.Init();
            fMain.IsEnabled = false;
            UserRegisterPanel.IsOpen = true;
        }


        private void Finish_RegUser_Click(object aSender, RoutedEventArgs e)
        {
            //store user to orderdetails
            string contactNumber = UserRegisterPanel.ContactNumber;
            if (!SMS.Vaildate(contactNumber))
            {
                Button registerBtn = aSender as Button;
                registerBtn.Background = new SolidColorBrush(Colors.Red);
                return;
            }

            fMain.IsEnabled = true;
            UserRegisterPanel.IsOpen = false;
            Contact.Background = new SolidColorBrush(Colors.LightGreen);


            List<FilterOption> filters = new List<FilterOption>();

            DAL_EN_Users user = new DAL_EN_Users();
            FilterOption op = new FilterOption();
            op.Field = user.CONTACT;
            op.Field.ValueAsString = contactNumber;
            op.OPBefore = FieldOperator.And;
            op.Operator = FieldOperator.Equal;
            filters.Add(op);

            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Users enUser = harness.Read(user, filters) as DAL_EN_Users;

                if (enUser.Key == DalConst.KEY_UNDEFINED)
                {
                    user.CONTACT.Value = contactNumber;
                    harness.Insert(user);
                    enUser = user;
                }

                rOrderFrame.CurrentOrderDetails.ID_USER.Value = enUser.Key;
                harness.Update(rOrderFrame.CurrentOrderDetails);
            }
        }

        private void Cancel_RegUser_Click(object aSender, RoutedEventArgs e)
        {
            UserRegisterPanel.IsOpen = false;
            fMain.IsEnabled = true;
        }



        private void RegisterDeliveryNumber_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            fDeliveryKeypad = new DeliveryRegisterKeypad(Finish_Reg_Click, Cancel_Reg_Click, rOrderFrame.SelectedDelivery?.DeliveryNumber);
            fDeliveryKeypad.Init();
            fMain.IsEnabled = false;
            fDeliveryKeypad.IsOpen = true;
        }

        private void FinishScheduledOrder(object sender, RoutedEventArgs e)
        {
            Contact.IsEnabled = true;
        }

        private void SetSchedule_Click(object sender, RoutedEventArgs e)
        {
            ScheduleSetting schedule = new ScheduleSetting(fMain, FinishScheduledOrder, rOrderFrame);
            schedule.Render();
        }


        private void Finish_Reg_Click(object aSender, RoutedEventArgs e)
        {
            fMain.IsEnabled = true;
            fDeliveryKeypad.IsOpen = false;
            rOrderFrame.UpdateDeliveryNumber(fDeliveryKeypad.DeliveryID);
        }


        private void Cancel_Reg_Click(object aSender, RoutedEventArgs e)
        {
            fMain.IsEnabled = true;
            fDeliveryKeypad.IsOpen = false;
        }

        private void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            //sending message
            if (rOrderFrame != null && rOrderFrame.CurrentOrderDetails != null && rOrderFrame.CurrentOrderDetails.ID_USER.Value > 0)
            {
                using (DalHarness harness = new DalHarness())
                {
                    DalEntity enUser = harness.Read(new DAL_EN_Users() { Key = rOrderFrame.CurrentOrderDetails.ID_USER.Value });
                    if (enUser.Key != DalConst.KEY_UNDEFINED)
                    {
                        string contact = enUser.Fields["CONTACT"].ValueAsString;
                        if (!contact.StartsWith("+1"))
                        {
                            contact = "+1" + contact;
                        }
                        string message = string.Format("Hello, This is LooBapBap\nYour order({0}) will be ready in about 5 mininutes.\n\nDo not reply or call to this number", rOrderFrame.CurrentOrderDetails.ID.Value);
                        MessageResource msgFeedback = null;
                        if (DalHarness.OPERATION_MODE == OperationMode.Production)
                        {
                            try
                            {
                                msgFeedback = TextService.SMS.SendSMS(message, contact);
                            }
                            catch (Exception ex)
                            {
                                ErrorLog.LogError(ex);
                            }
                        }
                        Button btn = sender as Button;
                        if (msgFeedback != null)
                        {
                            rOrderFrame.CurrentOrderDetails.IsMessageSentOut.Value = true;
                            harness.Update(rOrderFrame.CurrentOrderDetails);
                        }
                        else
                        {
                            rOrderFrame.CurrentOrderDetails.IsMessageSentOut.Value = false;
                            harness.Update(rOrderFrame.CurrentOrderDetails);
                        }
                        rOrderFrame.UpdateNotificationStatus();
                    }
                }
            }
        }

        public void AddCat(DAL_EN_MenuCategory aCategory, OD_List anOrderedPanel)
        {
            //Button cat = new Button();
            //cat.Content = aCategory.CAT_DESC.Value;
            //cat.Height = 50;
            BTN_MenuCategory cat = new BTN_MenuCategory(aCategory, fMenuItem, fMIBuilder, anOrderedPanel, fCat);
            if (fCat.Children.Count == 0)
            {
                cat.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }
            fCat.Children.Add(cat);
        }

        public DockPanel GetMenuPanel()
        {
            return fFrame;
        }
    }
}
