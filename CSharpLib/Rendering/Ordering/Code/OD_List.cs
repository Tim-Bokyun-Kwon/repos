using M3.CreditCardTerminal;
using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using M3.Devlivery.WebOnline;
using M3.Ordering;
using M3.Ordering.Comments;
using M3.Printing.Receipt;
using M3.Rendering.Tools;
using M3.WebApiClient;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
    public delegate void InitMenuCategory(DAL_EN_OrderDetails anOrderDetails);
    public delegate void MainOrderingPageRenderHandler(Ref_Order_Type aOrderType, DAL_EN_OrderDetails anOrderDetails);
    public delegate void GoBackToDashboard(Ref_Order_Type aOrderType);
    public delegate void ClearEntireOrderedItem(bool aNeedRerender = true);

    public class OD_List
    {
        public Processor_Updating_Tips TipsProcessor { get; set; }
        public InitMenuCategory MenuInit;

        public DockPanel fFrame;
        public StackPanel fOrderedListPanel;
        private Grid fOrderTypePnl;
        private Dictionary<int, DAL_EN_Menu> fMenusLookup;
        private Dictionary<int, int> fCountLookup;
        private TextBlock fSum;
        public Dictionary<string, OrderedItem> OrderedItems { get; private set; }
        public TextBlock fTotal;
        public Window Main;
        public DAL_EN_CashTrack CashTrack { get; set; }
        public DAL_EN_OrderDetails CurrentOrderDetails;
        public DAL_EN_Comments CurrentComment { get; set; }
        //public Dictionary<string, DAL_EN_Comments> ItemComments { get; set; } = new Dictionary<string, DAL_EN_Comments>();
        public DAL_EN_Scheduled_OrderDetails ScheduledOrder { get; set; }
        public Ref_Order_Type OrderType { get; set; }
        public DeliveryBase SelectedDelivery { get; set; }
        //public string DeliveryNumber = string.Empty;
        public Button NotificationService { get; set; }
        public Button RegisterID { get; set; }
        private Border orderTypeBorder;
        private ComboBox deliveryCmb;
        private ComboBox fOrderTypeCmb;

        //Things for delivery

        //things for overall orders
        public MainOrderingPageRenderHandler RerenderHandler { get; set; }
        private static Brush DefaultBackGround;
        private BLP_ProcessOrderDetails fOrderProcessor;
        public Button FinishBtn;
        private Button m_paymentBtn;
        private GoBackToDashboard fBackToDashboard;

        public const string BTN_PLACE_ORDER = "Place Order";
        public const string ONLINE_ORDER = "Online Order Placed";

        private object ClearPanelLock = new object();

        static OD_List()
        {
            DefaultBackGround = new Button().Background;
        }


        public OD_List(Window aMainWindow, GoBackToDashboard aBackToDashboard)
        {
            Main = aMainWindow;
            fBackToDashboard = aBackToDashboard;
            fOrderProcessor = new BLP_ProcessOrderDetails();
        }

        private void GenDeliveryCombo()
        {
            if (deliveryCmb != null)
                return;

            deliveryCmb = new ComboBox();
            deliveryCmb.ItemsSource = DeliveryManager.GetAllKeys();
            deliveryCmb.FontSize = 20;
            deliveryCmb.Background = Brushes.Yellow;
            deliveryCmb.SelectionChanged += Selection_Changed;

        }

        private ComboBox GenOrderTypeCombo()
        {
            ComboBox OrderTypeCmb = new ComboBox();
            List<string> types = new List<string>();
            foreach (string name in Enum.GetNames(typeof(Ref_Order_Type)))
            {
                if (name == Ref_Order_Type.None.ToString() || name == Ref_Order_Type.Online.ToString())
                    continue;

                types.Add(name);
            }
            OrderTypeCmb.ItemsSource = types;
            OrderTypeCmb.FontSize = 20;
            OrderTypeCmb.Background = Brushes.Yellow;
            OrderTypeCmb.SelectedItem = OrderType.ToString();
            OrderTypeCmb.SelectionChanged += OrderType_Selection_Changed;

            return OrderTypeCmb;
        }

        private void TakeoutReset_Click(object sender, RoutedEventArgs e)
        {
            BTN_Ref_Order_Type refOrderbtn = new BTN_Ref_Order_Type(OrderType);
            RerenderHandler(refOrderbtn.OrderType, new DAL_EN_OrderDetails());
        }

        private void ScheduleReset_Click(object sender, RoutedEventArgs e)
        {
            ClearEntireOrderedItems(true);
        }

        public void Initialize()
        {
            fFrame = new DockPanel();
            OrderedItems = new Dictionary<string, OrderedItem>();
            List<GridInfo> gridinfo = new List<GridInfo>();
            fOrderTypeCmb = GenOrderTypeCombo();
            //fOrderTypeCmb.SelectedItem = OrderType.ToString();
            gridinfo.Add(new GridInfo() { Component = fOrderTypeCmb });
            if (OrderType == Ref_Order_Type.Delievery)
            {
                GenDeliveryCombo();
                gridinfo.Add(new GridInfo()
                {
                    Component = deliveryCmb,
                });
            }
            else if (OrderType == Ref_Order_Type.TakeOut)
            {
                Button Resetbtn = new Button() { Content = "Reset" };
                Resetbtn.Click += TakeoutReset_Click;

                gridinfo.Add(new GridInfo()
                {
                    Component = Resetbtn,
                    Width = 0.5
                });
            }
            else if (OrderType == Ref_Order_Type.Schedule)
            {
                Button Resetbtn = new Button() { Content = "Finish Schedule" };
                Resetbtn.Click += ScheduleReset_Click;

                gridinfo.Add(new GridInfo()
                {
                    Component = Resetbtn,
                    Width = 0.5
                });
            }
            fOrderTypePnl = Gen_Grid.RenderGrid(gridinfo);
            orderTypeBorder = Gen_Border.RenderBorder();
            orderTypeBorder.Child = fOrderTypePnl;
            DockPanel.SetDock(orderTypeBorder, Dock.Top);
            fFrame.Children.Add(orderTypeBorder);
            TextBlock empty = new TextBlock() { Height = 20 };
            DockPanel.SetDock(empty, Dock.Top);
            fFrame.Children.Add(empty);

            fOrderedListPanel = new StackPanel();
            ScrollViewer scViewer = new ScrollViewer();
            scViewer.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
            scViewer.Content = fOrderedListPanel;
            DockPanel.SetDock(scViewer, Dock.Top);

            Border totalBooder = Gen_Border.RenderBorder();

            Grid totalGrid = new Grid();

            ColumnDefinition totalCol = new ColumnDefinition();
            totalCol.Width = new GridLength(4, GridUnitType.Star);
            ColumnDefinition btnCol = new ColumnDefinition();
            btnCol.Width = new GridLength(2, GridUnitType.Star);

            totalGrid.ColumnDefinitions.Add(totalCol);
            totalGrid.ColumnDefinitions.Add(btnCol);

            RowDefinition gridRow1 = new RowDefinition();
            gridRow1.Height = new GridLength(60);
            totalGrid.RowDefinitions.Add(gridRow1);


            Style roundBTNStyle = Application.Current.Resources["MenuCatRoundButton"] as Style;

            //will put dockpanel
            fTotal = new TextBlock();
            fTotal.Text = "Total:";
            fTotal.FontSize = 15;
            fTotal.MinHeight = 50;
            Grid.SetRow(fTotal, 0);
            Grid.SetColumn(fTotal, 0);
            totalGrid.Children.Add(fTotal);

            FinishBtn = new Button();
            FinishBtn.Content = BTN_PLACE_ORDER;
            FinishBtn.Style = roundBTNStyle;
            FinishBtn.Click += Handle_PlaceOrder;
            FinishBtn.IsEnabled = CurrentOrderDetails != null && CurrentOrderDetails.STATUS.Value != (int)Ref_Order_Status.NotPaid && CurrentOrderDetails.STATUS.Value != (int)Ref_Order_Status.FinishPayment && OrderType != Ref_Order_Type.Schedule;
            Grid.SetRow(FinishBtn, 0);
            Grid.SetColumn(FinishBtn, 1);
            totalGrid.Children.Add(FinishBtn);
            totalBooder.Background = new SolidColorBrush(Colors.Transparent);
            totalBooder.Child = totalGrid;

            DockPanel.SetDock(totalBooder, Dock.Bottom);

            List<GridInfo> paymentInfo = new List<GridInfo>();

            Button updateBtn = new Button() { Content = "Update Order" };
            updateBtn.Click += UpdateOrder_Click;
            updateBtn.Style = roundBTNStyle;
            updateBtn.Margin = new Thickness(5);
            updateBtn.IsEnabled = CurrentOrderDetails != null && (CurrentOrderDetails.STATUS.Value != (int)Ref_Order_Status.FinishPayment || OrderType == Ref_Order_Type.Delievery);
            paymentInfo.Add(new GridInfo() { Component = updateBtn });

            m_paymentBtn = new Button() { Content = "Payment" };
            m_paymentBtn.Click += MakePayment;
            m_paymentBtn.Margin = new Thickness(5);
            m_paymentBtn.Style = roundBTNStyle;
            m_paymentBtn.IsEnabled = CurrentOrderDetails != null && CurrentOrderDetails.STATUS.Value != (int)Ref_Order_Status.FinishPayment && OrderType != Ref_Order_Type.Delievery;
            if (TerminalManagement.MODE == TerminalMode.Sandbox)
            {
                m_paymentBtn.Background = new SolidColorBrush(Colors.Yellow);
                m_paymentBtn.Content = "Payment (SandBox Mode)";
            }
            if (CurrentOrderDetails != null && !CurrentOrderDetails.STATUS.IsNull)
            {
                m_paymentBtn.Background = GenColorByOrderStatus.GetBackGroundColor((Ref_Order_Status)CurrentOrderDetails.STATUS.Value);
            }
            paymentInfo.Add(new GridInfo() { Component = m_paymentBtn });

            Grid payment = Gen_Grid.RenderGrid(paymentInfo);
            payment.Height = 60;
            DockPanel.SetDock(payment, Dock.Bottom);

            fFrame.Children.Add(scViewer);

            fFrame.Children.Add(payment);
            fFrame.Children.Add(totalBooder);

            fSum = new TextBlock();
            DockPanel.SetDock(fSum, Dock.Bottom);
            fFrame.Children.Add(fSum);

            fMenusLookup = new Dictionary<int, DAL_EN_Menu>();
            fCountLookup = new Dictionary<int, int>();
            fOrderProcessor.InitOrderNumber();
        }

        public DockPanel Render()
        {
            return fFrame;
        }

        private void OrderType_Selection_Changed(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb != null && cmb.SelectedItem != null)
            {
                string deliveryName = cmb.SelectedItem.ToString();
                Ref_Order_Type cmborderType;
                if (Enum.TryParse(deliveryName, out cmborderType))
                {
                    OrderType = cmborderType;

                    BTN_Ref_Order_Type refOrderbtn = new BTN_Ref_Order_Type(OrderType);
                    RerenderHandler(refOrderbtn.OrderType, new DAL_EN_OrderDetails());
                }
            }
        }

        private void Selection_Changed(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb != null && cmb.SelectedItem != null)
            {
                string deliveryName = cmb.SelectedItem.ToString();
                DeliveryBase delType = DeliveryManager.GetDelivery(deliveryName);
                if (delType != null)
                {
                    if (SelectedDelivery != null && SelectedDelivery.TypeValue != delType.TypeValue)
                    {
                        ClearEntireOrderedItems(false);
                    }
                    SelectedDelivery = delType;
                    MenuInit?.Invoke(CurrentOrderDetails);
                }
            }
        }


        public void AddMenu(DAL_EN_Menu aMenu)
        {
            fMenusLookup[aMenu.PKEY.Value] = aMenu;
            if (fCountLookup.ContainsKey(aMenu.PKEY.Value))
                fCountLookup[aMenu.PKEY.Value]++;
            Grid menu = new Grid();
            ColumnDefinition CountCol = new ColumnDefinition();
            CountCol.Width = new GridLength(2, GridUnitType.Star);

            ColumnDefinition MenuNameCol = new ColumnDefinition();
            MenuNameCol.Width = new GridLength(6, GridUnitType.Star);

            ColumnDefinition priceCol = new ColumnDefinition();
            priceCol.Width = new GridLength(4, GridUnitType.Star);

            menu.ColumnDefinitions.Add(CountCol);
            menu.ColumnDefinitions.Add(MenuNameCol);
            menu.ColumnDefinitions.Add(priceCol);

            RowDefinition gridRow1 = new RowDefinition();
            gridRow1.Height = new GridLength(45);

            menu.RowDefinitions.Add(gridRow1);

            TextBlock count = new TextBlock();
            count.Text = fCountLookup[aMenu.PKEY.Value].ToString();
            Grid.SetRow(count, 0);
            Grid.SetColumn(count, 0);
            menu.Children.Add(count);

            TextBlock name = new TextBlock();
            name.Text = aMenu.NAME.Value;
            Grid.SetRow(name, 0);
            Grid.SetColumn(name, 1);
            menu.Children.Add(name);

            TextBlock unitPrice = new TextBlock();
            unitPrice.Text = aMenu.PRICE.ValueAsString;
            Grid.SetRow(unitPrice, 0);
            Grid.SetColumn(unitPrice, 2);
            menu.Children.Add(unitPrice);

            fOrderedListPanel.Children.Add(menu);

            //calculating sum
            double total = 0;
            foreach (KeyValuePair<int, int> menuCount in fCountLookup)
            {
                double price = fMenusLookup[menuCount.Key].PRICE.Value;
                total += price * menuCount.Value;
            }
            fSum.Text = total.ToString("0.##");
        }

        public PaymentInfo CalcTotal()
        {
            CreateOrderInfo info = GenCreateOrderInfo();
            return fOrderProcessor.CalcTotal(info);
        }

        public int CreateOrderDetails()
        {
            CreateOrderInfo info = GenCreateOrderInfo();

            return fOrderProcessor.DoCreateOrderDetails(info);
        }

        public void VoidOrder()
        {
            CreateOrderInfo info = GenCreateOrderInfo();
            fOrderProcessor.VoidOrder(info);
        }

        public void ManagementPrintOrder()
        {
            fOrderProcessor.CustomManagementPrintOrder(OrderedItems.Values.ToList(), CurrentOrderDetails);
        }


        public void PrintOrder(Button aSender)
        {
            try
            {
                string btnContent = aSender != null ? aSender.Content.ToString() : string.Empty;
                CreateOrderInfo info = GenCreateOrderInfo();

                fOrderProcessor.PrintOrder(btnContent, info);
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
            }
        }


        private void OpenPaymentPanel()
        {
            CreateOrderInfo info = GenCreateOrderInfo();
            PaymentInfo amount = fOrderProcessor.CalcTotal(info);

            PaymentPanelInfo pnlInfo = new PaymentPanelInfo()
            {
                anAmount = amount.Total,
                anItemOrdered = fOrderProcessor.GetOrderedItemsCloned(OrderedItems).Values.ToList(),
                OrderType = OrderType,
                Parent = Main,
                VerticalOffset = Main.Top,
                HorizontalOffset = Main.Left,
                aTipProcessor = TipsProcessor
            };
            pnlInfo.CustomCleanItemsHandler += ClearEntireOrderedItems;

            PaymentPanel paymentPnl = new PaymentPanel(pnlInfo);
            paymentPnl.Order = CurrentOrderDetails.Clone() as DAL_EN_OrderDetails;
            paymentPnl.Render();
        }

        private void UpdateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrderDetails.Key == DalConst.KEY_UNDEFINED)
                return;

            CreateOrderInfo info = GenCreateOrderInfo();
            fOrderProcessor.DoUpdateOrder(info);
        }

        private void MakePayment(object sender, RoutedEventArgs e)
        {
            UpdateOrder_Click(sender, e);
            bool result = PlaceOrder(sender, e);
            if (result)
            {
                OpenPaymentPanel();
            }
        }


        private CreateOrderInfo GenCreateOrderInfo()
        {
            PaymentInfo payInfo = fOrderProcessor.GenPaymentInfo(OrderedItems);

            WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();
            if (CurrentOrderDetails != null && CurrentOrderDetails.DELIVERY_TYPE.Value == Delivery_WebOnline.CONST_TYPE_VALUE)
            {
                payInfo.requestedStoreCreditAmount = storeCreditManager.GetStoreCreditRequested(CurrentOrderDetails.ID_USER.Value, CurrentOrderDetails.Key);
            }
            CreateOrderInfo info = new CreateOrderInfo()
            {
                ODList = this,
                PaymentInfo = payInfo,
                //DeliveryNumber = DeliveryNumber,
                SelectedDelivery = SelectedDelivery == null ? DeliveryManager.GetDefault() : SelectedDelivery,
                OrderedItems = OrderedItems,
                OrderNumberDate = DateTime.Now,
                OrderType = OrderType,
                Status = Ref_Order_Status.Placed,
                CurrentOrderDetails = CurrentOrderDetails,
                CurrentComment = CurrentComment,
                RerenderHandler = RerenderHandler,
                ClearEntireOrderedItemHandler = ClearEntireOrderedItems,
                BackToDashboard = fBackToDashboard
            };

            return info;
        }

        private void Handle_PlaceOrder(object sender, RoutedEventArgs e)
        {
            PlaceOrder(sender, e);
        }

        public bool PlaceOrder(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            const bool FAIL = false;
            const bool OK = true;

            string btnContent = btn != null ? btn.Content.ToString() : string.Empty;

            try
            {
                if (OrderType == Ref_Order_Type.Delievery)
                {
                    if (SelectedDelivery == null)
                    {
                        orderTypeBorder.Background = new SolidColorBrush(Colors.Red);
                        return FAIL;
                    }
                    else if (string.IsNullOrEmpty(SelectedDelivery.DeliveryNumber))
                    {
                        RegisterID.Background = new SolidColorBrush(Colors.Red);
                        return FAIL;
                    }
                    else
                    {
                        orderTypeBorder.Background = new SolidColorBrush(Colors.LightGray);
                        RegisterID.Background = DefaultBackGround;
                    }
                }

                if (!Validate())
                {
                    FinishBtn.Background = new SolidColorBrush(Colors.Red);
                    m_paymentBtn.Background = new SolidColorBrush(Colors.Red);
                    return FAIL;
                }

                CreateOrderInfo info = GenCreateOrderInfo();

                fOrderProcessor.PlaceOrder(btnContent, info);
                CurrentOrderDetails = info.CurrentOrderDetails;
                return OK;
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
                fBackToDashboard?.Invoke(OrderType);
                return FAIL;
            }
        }

        private bool Validate()
        {
            if(OrderedItems.Count == 0)
                return false;

            foreach (var orderItem in OrderedItems)
            {
                var result = orderItem.Value.Validate();
                if (!result)
                    return false;
            }

            return true;
        }

        public void UpdateNotificationStatus()
        {
            if (NotificationService == null)
                return;

            if (CurrentOrderDetails != null)
            {
                NotificationService.Content = CurrentOrderDetails.IsMessageSentOut.Value ? "Message already Sent out" : "Send Message";
                NotificationService.IsEnabled = CurrentOrderDetails != null && CurrentOrderDetails.ID_USER.Value > 0 && !CurrentOrderDetails.IsMessageSentOut.Value;
                NotificationService.Background = CurrentOrderDetails.IsMessageSentOut.Value ? new SolidColorBrush(Colors.DarkGray) : new SolidColorBrush(Colors.LightBlue);
            }
            else
            {
                NotificationService.Content = "Send Message";
                NotificationService.IsEnabled = false;
            }
        }


        private void LoadOrderComment(DAL_EN_OrderDetails anOrderDetails, DalHarness aHarness)
        {
            DAL_EN_Comments orderComment = new DAL_EN_Comments();
            orderComment.ThemeId.Value = DAL_EN_OrderDetails.ThemeId;
            orderComment.ID_ENTITY.Value = anOrderDetails.Key;
            FilterOption filter = new FilterOption() { Field = orderComment.ThemeId, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            List<FilterOption> option = new List<FilterOption>() { filter };
            aHarness.Read(orderComment, option);

            CurrentComment = orderComment;
        }

        private Grid GenDiscountedItem(DAL_EN_Payment aPayment)
        {
            if (aPayment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Discount)
            {
                string discountName = string.Empty;
                using (DalHarness harness = new DalHarness())
                {
                    DalEntity discount = harness.Read(new DAL_EN_Discount_Type() { Key = aPayment.ID_SOURCE.Value });
                    discountName = discount.Fields["NAME"].ValueAsString;
                }
                GridInfo numberInfo = new GridInfo() { Component = new TextBlock() { Text = "1", FontSize = 20, TextAlignment = TextAlignment.Center }, Width = 1 };
                GridInfo discountNameInfo = new GridInfo() { Component = new TextBlock() { Text = $"{discountName} Discount", FontSize = 15, TextAlignment = TextAlignment.Center }, Width = 4 };
                GridInfo discountAmountInfo = new GridInfo() { Component = new TextBlock() { Text = "$ " + aPayment.AMOUNT.Value.ToString("N2"), FontSize = 20, TextAlignment = TextAlignment.Center }, Width = 2 };
                Grid itemPortion = Gen_Grid.RenderGrid(new List<GridInfo>() { numberInfo, discountNameInfo, discountAmountInfo });
                return Gen_Grid.RenderGrid(new List<GridInfo>() { new GridInfo() { Component = itemPortion }, new GridInfo() { Component = new TextBlock() { FontSize = 15 } } });
            }


            return null;
        }

        private double LoadingDiscountedPayments(DAL_EN_OrderDetails anOrderDetails)
        {
            double discountedAmount = 0;
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> payments = harness.ReadEntities(new DAL_EN_Payment() { ParentKey = anOrderDetails.Key });
                foreach (DalEntity enPayment in payments)
                {
                    DAL_EN_Payment payment = enPayment as DAL_EN_Payment;
                    if (payment.SOURCE_TYPE.Value > (int)Ref_Payment_Method.Cash)
                    {
                        Grid item = GenDiscountedItem(payment);
                        if (item != null)
                        {
                            discountedAmount += payment.AMOUNT.Value;
                            fOrderedListPanel.Children.Add(item);
                        }
                    }
                }
            }

            return discountedAmount;
        }

        public void LoadingOrderedItems(DAL_EN_OrderDetails anOrderDetails)
        {
            CurrentComment = null;
            if (anOrderDetails == null || anOrderDetails.Key == DalConst.KEY_UNDEFINED)
                return;

            CurrentOrderDetails = anOrderDetails.Clone() as DAL_EN_OrderDetails;
            UpdateNotificationStatus();
            if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
            {
                GenDeliveryCombo();
                DeliveryBase selectedDelivery = DeliveryManager.GetDelivery(anOrderDetails.DELIVERY_TYPE.Value);
                SelectedDelivery = selectedDelivery;
                if (deliveryCmb.SelectedItem == null || deliveryCmb.SelectedItem.ToString() != SelectedDelivery.ID)
                {
                    deliveryCmb.SelectedItem = SelectedDelivery.ID;
                }
                SelectedDelivery.DeliveryNumber = anOrderDetails.DELIVERY_ID.Value;
            }
            using (DalHarness harness = new DalHarness())
            {
                LoadOrderComment(CurrentOrderDetails, harness);
                List<DalEntity> orderItems = harness.ReadEntities(new DAL_EN_Order_Item() { ParentKey = anOrderDetails.Key });
                foreach (DalEntity enItem in orderItems)
                {
                    DAL_EN_Order_Item item = enItem as DAL_EN_Order_Item;
                    DAL_EN_Menu menu = new DAL_EN_Menu();
                    menu.Key = item.ID_MENU.Value;
                    harness.Read(menu);


                    if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
                    {
                        UpdateDeliveryPrice(anOrderDetails, harness, item, menu);
                    }

                    LoadSubMenus(anOrderDetails, harness, item, menu);
                }

                //loading discounts
                double discountedAmount = LoadingDiscountedPayments(anOrderDetails);

                CreateOrderInfo info = GenCreateOrderInfo();
                info.DiscountedAmount = discountedAmount;
                fOrderProcessor.CalcTotal(info);
            }

        }


        private void LoadSubMenus(DAL_EN_OrderDetails anOrderDetails, DalHarness harness, DAL_EN_Order_Item item, DAL_EN_Menu menu)
        {
            List<DalEntity> subItems = harness.ReadEntities(new DAL_EN_Sub_Order_Item() { ParentKey = item.Key });
            List<CHK_SubMenuItem> selected = new List<CHK_SubMenuItem>();
            List<DAL_EN_Sub_Menu> subMenus = new List<DAL_EN_Sub_Menu>();
            foreach (DalEntity enSubItem in subItems)
            {
                DAL_EN_Sub_Order_Item subItem = enSubItem as DAL_EN_Sub_Order_Item;
                DAL_EN_Sub_Menu subMenu = new DAL_EN_Sub_Menu();
                subMenu.Key = subItem.ID_SUB_MENU.Value;
                harness.Read(subMenu);
                if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
                {
                    //update sub item price for delivery
                }
                selected.Add(new CHK_SubMenuItem(subMenu));
                subMenus.Add(subMenu);
            }
            BLP_ProcessOrderDetails bLP_ProcessOrder = new BLP_ProcessOrderDetails();
            DAL_EN_Comments comment = bLP_ProcessOrder.LoadItemComment(item);

            OrderedItem oItem;
            string itemKey = OrderedItem.GetOrderedItemId(menu, subMenus, comment);
            if (OrderedItems.ContainsKey(itemKey))
            {
                oItem = OrderedItems[itemKey];
                oItem.Count++;
                oItem.Update();
            }
            else
            {
                oItem = new OrderedItem(this, menu, comment);
                oItem.Count = item.QUANTITY.Value;
                oItem.Render();
                oItem.UpdateSubMenus(selected);
                OrderedItems[itemKey] = oItem;
                DockPanel.SetDock(oItem.OrderItemFrame, Dock.Top);
                fOrderedListPanel.Children.Add(oItem.OrderItemFrame);
            }

        }

        private void UpdateDeliveryPrice(DAL_EN_OrderDetails anOrderDetails, DalHarness harness, DAL_EN_Order_Item item, DAL_EN_Menu menu)
        {
            //updating price for delivery order type
            List<FilterOption> filters = new List<FilterOption>();
            DAL_EN_Delivery_Price delPrice = new DAL_EN_Delivery_Price();

            FilterOption menuFilter = new FilterOption() { Field = item.ID_MENU, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            filters.Add(menuFilter);

            FilterOption delTypeFilter = new FilterOption() { OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            delTypeFilter.Field = delPrice.DeliveryType;
            delTypeFilter.Field.ValueAsString = anOrderDetails.DELIVERY_TYPE.ValueAsString;
            filters.Add(delTypeFilter);

            harness.Read(delPrice, filters);
            if (delPrice.PKEY.Value > 0 && delPrice.PRICE.Value > 0)
            {
                menu.PRICE.Value = delPrice.PRICE.Value;
            }
        }

        public void UpdateDeliveryNumber(string aDeliveryNumber)
        {
            if (string.IsNullOrEmpty(aDeliveryNumber))
                return;

            SelectedDelivery.DeliveryNumber = aDeliveryNumber;
            if (CurrentOrderDetails != null && CurrentOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery && CurrentOrderDetails.Key > 0)
            {
                using (DalHarness harness = new DalHarness())
                {
                    CurrentOrderDetails.DELIVERY_ID.Value = aDeliveryNumber;
                    harness.Update(CurrentOrderDetails);
                }
            }
        }



        public void ClearEntireOrderedItems(bool aNeedRerender = true)
        {
            lock (ClearPanelLock)
            {
                fOrderedListPanel.Children.Clear();
                OrderedItems.Clear();
                CurrentOrderDetails = null;
                CurrentComment = null;
                SelectedDelivery = null;
                UpdateNotificationStatus();
                CreateOrderInfo info = GenCreateOrderInfo();
                fOrderProcessor.CalcTotal(info);
                CurrentOrderDetails = new DAL_EN_OrderDetails();
                if (aNeedRerender)
                {
                    RerenderHandler?.Invoke(OrderType, CurrentOrderDetails);
                }
            }
        }
    }
}
