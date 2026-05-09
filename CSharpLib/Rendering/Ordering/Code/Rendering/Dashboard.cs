using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using M3.Devlivery.WebOnline;
using M3.Ordering;
using M3.Printing.Receipt;
using M3.Rendering.Settings;
using M3.Rendering.StoreCredit;
using M3.Rendering.Tools;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace M3.Rendering.Ordering
{
    public class Dashboard
    {
        private Grid fFrame;
        private Dictionary<int, List<DAL_EN_OrderDetails>> fOrders;
        private Dictionary<int, DAL_EN_Users> fUsers;
        private StackPanel fDetails;
        private ScrollViewer fOrderListDetails;
        private Window fMainWindow;
        public Processor_Updating_Tips TipsProcessor;
        public Processor_ScheduledOrder ScheduledOrderProcesser;
        private DatePicker fStartPicker;
        public Ref_Order_Type CurrentOrderType = Ref_Order_Type.None;
        private Dictionary<Ref_Order_Type, BTN_Ref_Order_Type> fTypeButtons = new Dictionary<Ref_Order_Type, BTN_Ref_Order_Type>();

        public static Color DefaultBTN_Color;
        public static Color SelectedColor;

        static Dashboard()
        {
            DefaultBTN_Color = (Color)ColorConverter.ConvertFromString("#FFDDDDDD");
            SelectedColor = Color.FromRgb(207, 236, 250);
            Delivery_WebOnline.OnlineOrderServiceActiveChanged += OnlineOrderStateChanged;
        }

        public Dashboard(Window aMainWindow)
        {
            fFrame = new Grid();
            fMainWindow = aMainWindow;
            fStartPicker = new DatePicker();
            fStartPicker.SelectedDate = DateTime.Today;
            fStartPicker.SelectedDateChanged += StartPicker_Changed;
            fStartPicker.LayoutTransform = new ScaleTransform(1.5, 1.5);
            //fStartPicker.Height = ITEM_HEIGHT;
            if (TipsProcessor == null)
            {
                TipsProcessor = new Processor_Updating_Tips();
                TipsProcessor.Start();
            }
            if (ScheduledOrderProcesser == null)
            {
                ScheduledOrderProcesser = new Processor_ScheduledOrder();
                ScheduledOrderProcesser.Start();
            }
            SetupColumnsRows();
        }

        public Grid Render()
        {
            InitOrderDetails();
            InitFrame();
            OrderType_Click(null, null);

            return fFrame;
        }

        private void InitOrderDetails()
        {
            DAL_EN_OrderDetails emptyOrderDetails = new DAL_EN_OrderDetails() { Key = DalConst.KEY_UNDEFINED };
            FilterOption dateFilter = new FilterOption();
            dateFilter.Field = emptyOrderDetails.DATE.Clone();
            dateFilter.Field.ValueAsString = fStartPicker.SelectedDate.Value.ToString();
            dateFilter.OPBefore = FieldOperator.And;
            dateFilter.Operator = FieldOperator.GraterThanEqual;

            FilterOption dateUpperFilter = new FilterOption();
            dateUpperFilter.Field = emptyOrderDetails.DATE.Clone();
            dateUpperFilter.Field.ValueAsString = fStartPicker.SelectedDate.Value.AddDays(1).ToString();
            dateUpperFilter.OPBefore = FieldOperator.And;
            dateUpperFilter.Operator = FieldOperator.LessThan;

            List<FilterOption> filter = new List<FilterOption>();
            filter.Add(dateFilter);
            filter.Add(dateUpperFilter);

            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> allOrderDetails = harness.ReadEntities(emptyOrderDetails, filter);

                List<DalEntity> allUsers = harness.ReadEntities(new DAL_EN_Users());
                fUsers = new Dictionary<int, DAL_EN_Users>();
                foreach (DalEntity enUser in allUsers)
                {
                    DAL_EN_Users user = enUser as DAL_EN_Users;
                    fUsers[user.Key] = user;
                }

                fOrders = new Dictionary<int, List<DAL_EN_OrderDetails>>();

                foreach (DalEntity en in allOrderDetails)
                {
                    DAL_EN_OrderDetails orDetails = en as DAL_EN_OrderDetails;
                    if (!fOrders.ContainsKey(orDetails.ID_ORDER_TYPE.Value))
                    {
                        fOrders[orDetails.ID_ORDER_TYPE.Value] = new List<DAL_EN_OrderDetails>();
                    }
                    fOrders[orDetails.ID_ORDER_TYPE.Value].Add(orDetails);
                }
            }
        }


        private const int SETTING_FONT_SIZE = 15;
        private bool IsSettingExpaned = false;
        private StackPanel RenderSettings()
        {
            StackPanel navIconPanel = new StackPanel();

            List<GridInfo> infos = new List<GridInfo>();

            BitmapImage btMap = new BitmapImage();
            btMap.BeginInit();
            string imageFilePath = Path.GetFullPath(@".\Images\SettingsIcon.png");

            if (File.Exists(imageFilePath))
            {
                btMap.UriSource = new Uri(imageFilePath);
            }
            btMap.DecodePixelWidth = 200;
            btMap.EndInit();

            Image settingImg = new Image() { Source = btMap, Height = 50 };
            Button settings = new Button() { Content = settingImg, FontSize = SETTING_FONT_SIZE, Style = Application.Current.Resources["MenuCatRoundButton"] as Style, Margin = new Thickness(5), Height = CAT_BTN_HEIGHT };
            settings.Click += SettingImage_Click;
            switch (DalHarness.OPERATION_MODE)
            {
                case OperationMode.Debug:
                    settings.Background = new SolidColorBrush(Colors.Red);
                    break;
                case OperationMode.Remote:
                    settings.Background = new SolidColorBrush(Colors.Blue);
                    break;

            }

            navIconPanel.Children.Add(settings);
            if (IsSettingExpaned)
            {
                Border border = Gen_Border.RenderBorder();
                border.Margin = new Thickness(5);
                border.Margin = new Thickness(10, 0, 10, 15);
                border.Background = new SolidColorBrush(Colors.BurlyWood);
                StackPanel settingsBtn = RenderSettingButtons();
                settingsBtn.Background = new SolidColorBrush(Colors.BurlyWood);
                border.Child = settingsBtn;
                navIconPanel.Children.Add(border);
            }

            return navIconPanel;
        }

        private static Button onlineOrderActivation;
        private const int SETTINGS_BTN_HEIGHT = 50;
        private StackPanel RenderSettingButtons()
        {
            StackPanel result = new StackPanel();
            Button SalesSummary = new Button()
            {
                Content = "Sales Summary",
                Style = Application.Current.Resources["MenuCatRoundButton"] as Style,
                Margin = new Thickness(5),
                FontSize = SETTING_FONT_SIZE,
                Background = new SolidColorBrush(Colors.Bisque),
                Height = SETTINGS_BTN_HEIGHT
            };
            SalesSummary.Click += SalesSummary_Click;
            result.Children.Add(SalesSummary);

            Button settings = new Button()
            {
                Content = "Settings",
                FontSize = SETTING_FONT_SIZE,
                Style = Application.Current.Resources["MenuCatRoundButton"] as Style,
                Margin = new Thickness(5),
                Background = new SolidColorBrush(Colors.Bisque),
                Height = SETTINGS_BTN_HEIGHT
            };
            settings.Click += Settings_Click;
            result.Children.Add(settings);

            Button storeCredit = new Button()
            {
                Content = "Store Credit",
                FontSize = SETTING_FONT_SIZE,
                Style = Application.Current.Resources["MenuCatRoundButton"] as Style,
                Margin = new Thickness(5),
                Background = new SolidColorBrush(Colors.Bisque),
                Height = SETTINGS_BTN_HEIGHT
            };
            storeCredit.Click += StoreCredit_Click;
            result.Children.Add(storeCredit);



            Button menu = new Button()
            {
                Content = "Menu",
                FontSize = SETTING_FONT_SIZE,
                Style = Application.Current.Resources["MenuCatRoundButton"] as Style,
                Margin = new Thickness(5),
                Background = new SolidColorBrush(Colors.Bisque),
                Height = SETTINGS_BTN_HEIGHT
            };
            menu.Click += Menu_Click;
            result.Children.Add(menu);

            Button CashDrawer = new Button()
            {
                Content = "Open CashDrawer",
                FontSize = SETTING_FONT_SIZE,
                Style = Application.Current.Resources["MenuCatRoundButton"] as Style,
                Margin = new Thickness(5),
                Background = new SolidColorBrush(Colors.Bisque),
                Height = SETTINGS_BTN_HEIGHT
            };
            CashDrawer.Click += OpenCashDrawer_Click;
            result.Children.Add(CashDrawer);

            onlineOrderActivation = new Button()
            {
                Content = GetOnlieOrderuttonLabel(),
                FontSize = SETTING_FONT_SIZE,
                Style = Application.Current.Resources["MenuCatRoundButton"] as Style,
                Margin = new Thickness(5),
                Background = GetOnlieOrderButtonBackground(true),
                Height = SETTINGS_BTN_HEIGHT
            };
            onlineOrderActivation.Click += OnlineOrderStateChange_Click;
            result.Children.Add(onlineOrderActivation);

            return result;
        }

        private static string GetOnlieOrderuttonLabel()
        {
            return Delivery_WebOnline.OnlineOrderServiceActive ? "Deactivate Onlie Order" : "Activate Online Order";
        }

        private static Brush GetOnlieOrderButtonBackground(bool isSetting)
        {
            if (isSetting)
            {
                return Delivery_WebOnline.OnlineOrderServiceActive ? new SolidColorBrush(Colors.Red) : new SolidColorBrush(Colors.LightGreen);
            }

            return Delivery_WebOnline.OnlineOrderServiceActive ? new SolidColorBrush(Colors.LightGreen) : new SolidColorBrush(Colors.Red);
        }


        private void SalesSummary_Click(object sender, RoutedEventArgs e)
        {
            Authorization_Keypad authoriztion = new Authorization_Keypad(fMainWindow, OpenSalesSummary, KeyPadMode.Admin);
            authoriztion.Render();
        }

        private void OpenSalesSummary(object sender, RoutedEventArgs e)
        {
            using (DalHarness harness = new DalHarness())
            {
                string code = sender.ToString();
                SalesSummary summary = new SalesSummary(fMainWindow, code, CurrentOrderType);
                Grid summrayGrid = summary.RenderSummary();

                fMainWindow.Content = summrayGrid;
            }
        }

        private void SettingImage_Click(object sender, RoutedEventArgs e)
        {
            IsSettingExpaned = !IsSettingExpaned;
            InitFrame();
            OrderType_Click(null, null);
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            Authorization_Keypad authoriztion = new Authorization_Keypad(fMainWindow, OpenSettings, KeyPadMode.Admin);
            authoriztion.Render();
        }

        private void StoreCredit_Click(object sender, RoutedEventArgs e)
        {
            Authorization_Keypad authoriztion = new Authorization_Keypad(fMainWindow, OpenStoreCredit, KeyPadMode.Store);
            authoriztion.Render();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            Authorization_Keypad authoriztion = new Authorization_Keypad(fMainWindow, OpenMenu, KeyPadMode.Store);
            authoriztion.Render();
        }

        private void OpenCashDrawer_Click(object sender, RoutedEventArgs e)
        {
            Authorization_Keypad authoriztion = new Authorization_Keypad(fMainWindow, DoOpenCashDrawer, KeyPadMode.Custom);
            authoriztion.Render();
        }

        private void OnlineOrderStateChange_Click(object sender, RoutedEventArgs e)
        {
            Delivery_WebOnline.OnlineOrderServiceActive = !Delivery_WebOnline.OnlineOrderServiceActive;

            if (onlineOrderActivation == null || m_onlineDashboardBtn == null)
                return;

            if (!IsServerAlive())
                return;

            onlineOrderActivation.Content = GetOnlieOrderuttonLabel();
            onlineOrderActivation.Background = GetOnlieOrderButtonBackground(true);
            m_onlineDashboardBtn.Background = GetOnlieOrderButtonBackground(false);
        }

        bool IsServerAlive()
        {
            try
            {
                const string url = "http://127.0.0.1:8733/API/ProcessRequests/GetOnlineOrderState";

                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromMilliseconds(500);
                var response = client.GetAsync(url).GetAwaiter().GetResult();
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private static void OnlineOrderStateChanged(object sender, EventArgs e)
        {
            if (onlineOrderActivation == null || m_onlineDashboardBtn == null)
                return;

            onlineOrderActivation.Content = GetOnlieOrderuttonLabel();
            onlineOrderActivation.Background = GetOnlieOrderButtonBackground(true);
            m_onlineDashboardBtn.Background = GetOnlieOrderButtonBackground(false);
        }


        private void Dashborad_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dsh = new Dashboard(fMainWindow);
            dsh.CurrentOrderType = CurrentOrderType;
            fMainWindow.Content = dsh.Render();
        }

        private void DoOpenCashDrawer(object sender, RoutedEventArgs e)
        {
            Printing.Receipt.CashDrawer_Management.OpenCashDrawer();
        }

        private void OpenSettings(object sender, RoutedEventArgs e)
        {
            SettingsManagement settings = new SettingsManagement(fMainWindow, Dashborad_Click);
            Grid settingsGrid = settings.Render();

            fMainWindow.Content = settingsGrid;
        }


        private void OpenStoreCredit(object sender, RoutedEventArgs e)
        {
            KeyPadMode level = KeyPadMode.Default;
            string[] levelCodes = sender.ToString().Split(',');
            foreach (string code in levelCodes)
            {
                if (Enum.TryParse(code, out level))
                {
                    break;
                }
            }

            StoreCreditPanel scPnl = new StoreCreditPanel(fMainWindow, level, Dashborad_Click);
            Grid scGrid = scPnl.Render();

            fMainWindow.Content = scGrid;
        }

        private void OpenMenu(object sender, RoutedEventArgs e)
        {
            KeyPadMode level = KeyPadMode.Default;
            string[] levelCodes = sender.ToString().Split(',');
            foreach (string code in levelCodes)
            {
                if (Enum.TryParse(code, out level))
                {
                    break;
                }
            }
            MenuSettingPanel emSetting = new MenuSettingPanel(fMainWindow, level, Dashborad_Click);
            Grid scGrid = emSetting.Render();

            fMainWindow.Content = scGrid;
        }

        private void SetupColumnsRows()
        {
            ColumnDefinition navIconColumn = new ColumnDefinition();
            navIconColumn.Width = new GridLength(10, GridUnitType.Star);
            fFrame.ColumnDefinitions.Add(navIconColumn);

            ColumnDefinition orderColumn = new ColumnDefinition();
            orderColumn.Width = new GridLength(90, GridUnitType.Star);
            fFrame.ColumnDefinitions.Add(orderColumn);

            RowDefinition detailsRow = new RowDefinition();
            detailsRow.Height = new GridLength(100, GridUnitType.Star);
            fFrame.RowDefinitions.Add(detailsRow);
        }

        private const int CAT_BTN_HEIGHT = 80;


        private static BTN_Ref_Order_Type m_onlineDashboardBtn;
        private void InitFrame()
        {
            fFrame.Children.Clear();
            StackPanel settingsGrid = RenderSettings();
            Grid.SetRow(settingsGrid, 0);
            Grid.SetColumn(settingsGrid, 0);
            fFrame.Children.Add(settingsGrid);

            int idx = 0;
            foreach (int otValue in Enum.GetValues(typeof(Ref_Order_Type)))
            {
                if (otValue == DalConst.KEY_UNDEFINED)
                    continue;

                Ref_Order_Type orType = (Ref_Order_Type)otValue;
                BTN_Ref_Order_Type tbn = new BTN_Ref_Order_Type(orType);
                tbn.Content = orType.ToString();
                tbn.FontSize = 20;
                tbn.Click += OrderType_Click;
                tbn.Background = (int)CurrentOrderType == otValue ? new SolidColorBrush(SelectedColor) : new SolidColorBrush(DefaultBTN_Color);
                if (otValue == (int)Ref_Order_Type.Online)
                {
                    m_onlineDashboardBtn = tbn;
                    tbn.Background = GetOnlieOrderButtonBackground(false);
                }
                tbn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
                tbn.Margin = new Thickness(5);
                tbn.Height = CAT_BTN_HEIGHT;
                fTypeButtons[orType] = tbn;

                settingsGrid.Children.Add(tbn);
            }


            fDetails = new StackPanel();

            Border border = new Border();
            border.Background = new SolidColorBrush(Colors.White);
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            border.CornerRadius = new CornerRadius(5);


            fOrderListDetails = new ScrollViewer();
            fOrderListDetails.Content = fDetails;
            border.Child = fOrderListDetails;

            Grid.SetRow(border, 0);
            Grid.SetColumn(border, 1);
            fFrame.Children.Add(border);
        }


        private List<GridInfo> CreateInitPanel(Ref_Order_Type aOrderType)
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
                BTN_Ref_Order_Type newBtn = new BTN_Ref_Order_Type(aOrderType);
                newBtn.Content = "New";
                newBtn.Height = ITEM_HEIGHT;
                newBtn.FontSize = 15;
                newBtn.Margin = new Thickness(2);
                newBtn.Click += ProcessOrderDetails;
                newBtn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;

                info.Add(new GridInfo() { Component = newBtn });
            }

            return info;
        }


        public const int NUMBER_ITEM_ROW = 8;
        public const int ITEM_HEIGHT = 80;
        private void RenderTakeoutDeliveryItems(StackPanel aPanel, Ref_Order_Type aOrderType)
        {
            CurrentOrderType = aOrderType;
            double totalHeight = fFrame.RowDefinitions.Count == 3 ? fFrame.RowDefinitions[2].ActualHeight : fMainWindow.ActualHeight - 200;
            List<GridInfo> gridInfo = CreateInitPanel(aOrderType);

            if (fOrders.ContainsKey((int)aOrderType))
            {
                List<DAL_EN_OrderDetails> allOrders = fOrders[(int)aOrderType];
                allOrders.Sort((T1, T2) => { return T1.ID.Value.CompareTo(T2.ID.Value); });
                for (int idx = 0; idx < allOrders.Count; idx++)
                {
                    try
                    {
                        DAL_EN_OrderDetails orderD = allOrders[idx];
                        BTN_OrderDetails od = new BTN_OrderDetails(orderD);
                        od.Margin = new Thickness(2);
                        od.Height = ITEM_HEIGHT;
                        string orderDisplay = string.Format("{0} ({1}) ", orderD.ID.ValueAsString, Process_Printing.GetStatusDisplay(orderD.STATUS.Value));
                        string cuscontact = orderD.DATE.Value.ToShortTimeString();
                        if (orderD.ID_USER.Value != DalConst.KEY_UNDEFINED && fUsers.ContainsKey(orderD.ID_USER.Value))
                        {
                            var user = fUsers[orderD.ID_USER.Value];
                            string contact = user.CONTACT.Value;
                            if (!string.IsNullOrEmpty(cuscontact) && !string.IsNullOrEmpty(contact) && contact.Length >= 4)
                            {
                                orderDisplay += "\n" + cuscontact + "\n" + contact.Substring(contact.Length - 4);
                            }
                            else if (!string.IsNullOrEmpty(user.FNAME.Value) && !string.IsNullOrEmpty(user.LNAME.Value))
                            {
                                orderDisplay += "\n" + cuscontact + "\n" + $"{user.FNAME.Value} {user.LNAME.Value}";
                            }
                        }
                        else
                        {
                            orderDisplay += "\n" + cuscontact;
                        }

                        if (aOrderType == Ref_Order_Type.Delivery && !orderD.DELIVERY_TYPE.IsNull)
                        {
                            DeliveryBase delType = DeliveryManager.GetDelivery(orderD.DELIVERY_TYPE.Value);
                            orderDisplay += "\n" + delType.ID;
                        }
                        else if (aOrderType == Ref_Order_Type.Online)
                        {
                            orderDisplay += "\n" + orderD.DELIVERY_ID.Value;
                        }

                        GridInfo orderinfo = new GridInfo() { Component = new TextBlock() { Text = orderDisplay, FontSize = 13, HorizontalAlignment = HorizontalAlignment.Left } };
                        od.Content = Gen_Grid.RenderGrid(new List<GridInfo>() { orderinfo });
                        od.Background = GenColorByOrderStatus.GetBackGroundColor((Ref_Order_Status)orderD.STATUS.Value);
                        od.Click += ProcessOrderDetails;
                        od.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;

                        gridInfo.Add(new GridInfo() { Component = od });
                        if (gridInfo.Count == NUMBER_ITEM_ROW)
                        {
                            Grid gridRow = Gen_Grid.RenderGrid(gridInfo);
                            aPanel.Children.Add(gridRow);
                            gridInfo = new List<GridInfo>();
                        }
                    }
                    catch (Exception e)
                    {
                        ErrorLog.LogError(e);
                    }
                }
            }
            if (gridInfo.Count > 0)
            {
                while (gridInfo.Count < NUMBER_ITEM_ROW)
                {
                    gridInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "" } });
                }
                Grid gridRow = Gen_Grid.RenderGrid(gridInfo);
                aPanel.Children.Add(gridRow);
            }
        }

        private void StartPicker_Changed(object aSender, RoutedEventArgs events)
        {
            InitOrderDetails();
            fFrame.Children.Clear();
            InitFrame();
            RenderTakeoutDeliveryItems(fDetails, CurrentOrderType);
        }

        private void RenderScheduleItems(StackPanel aPanel, Ref_Order_Type aOrderType)
        {
            List<GridInfo> subDetails = CreateInitPanel(aOrderType);
            aPanel.Children.Add(Gen_Grid.RenderGrid(subDetails));
        }

        private void OrderType_Click(object sender, RoutedEventArgs e)
        {
            fDetails.Children.Clear();
            BTN_Ref_Order_Type btn = sender as BTN_Ref_Order_Type;
            if (btn == null)
            {
                btn = new BTN_Ref_Order_Type(CurrentOrderType);
            }
            else
            {
                CurrentOrderType = btn.OrderType;
                foreach (KeyValuePair<Ref_Order_Type, BTN_Ref_Order_Type> btnType in fTypeButtons)
                {
                    if (btnType.Key == btn.OrderType)
                    {
                        btnType.Value.Background = new SolidColorBrush(SelectedColor);
                    }
                    else if (btnType.Key == Ref_Order_Type.Online)
                    {
                        btnType.Value.Background = GetOnlieOrderButtonBackground(false);
                    }
                    else
                    {
                        btnType.Value.Background = new SolidColorBrush(DefaultBTN_Color);
                    }
                }
            }

            switch (btn.OrderType)
            {
                case Ref_Order_Type.Schedule:
                    RenderSchedule(fDetails);
                    break;

                case Ref_Order_Type.Hall:
                    break;

                case Ref_Order_Type.TakeOut:
                case Ref_Order_Type.Delivery:
                default:
                    RenderTakeoutDeliveryItems(fDetails, btn.OrderType);
                    break;
            }
        }

        private void RenderSchedule(StackPanel aPanel)
        {
            Dsh_Schedule schedule = new Dsh_Schedule(ProcessOrderDetails, fUsers);
            ScrollViewer schedulePanel = schedule.CreateSchedulePanel();
            aPanel.Children.Add(schedulePanel);
        }


        //need to modify code to work with given orderdetails
        private void RenderingOrderPage(Ref_Order_Type aOrderType, DAL_EN_OrderDetails anOrderDetails)
        {
            RD_Ordering order = new RD_Ordering(fMainWindow, TipsProcessor);
            order.OrderType = aOrderType;
            order.Initialize(anOrderDetails, RenderingOrderPage, BackToDashboard);
            //retrieving menu categoty
            order.LoadingOrderedItems(anOrderDetails);
            Grid menuPanel = order.Render();
            fMainWindow.Content = menuPanel;
        }

        private void ProcessOrderDetails(object sender, RoutedEventArgs e)
        {
            if (!M3.IpManager.IpManager.InternetConnected)
            {
                MessageboxManager msg = new MessageboxManager();
                msg.ShowMessagebox("Internet connection is not established", "Internet Connection Error", MessageBoxImage.Error);
            }


            BTN_OrderDetails btn = sender as BTN_OrderDetails;
            if (btn != null)
            {
                //loading existing order
                RenderingOrderPage((Ref_Order_Type)btn.OrderDetails.ID_ORDER_TYPE.Value, btn.OrderDetails);
            }
            else
            {
                //for new order
                BTN_Ref_Order_Type refOrderbtn = sender as BTN_Ref_Order_Type;
                RenderingOrderPage(refOrderbtn.OrderType, new DAL_EN_OrderDetails());
            }
        }


        private void BackToDashboard(Ref_Order_Type OrderType)
        {
            Dashboard dsh = new Dashboard(fMainWindow);
            dsh.CurrentOrderType = OrderType;
            fMainWindow.Content = dsh.Render();
        }
    }
}
