using M3.CreditCardTerminal;
using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Fields;
using M3.Dal.Harness;
using M3.Ordering;
using M3.Ordering.Discount;
using M3.Ordering.StoreCredit;
using M3.Printing.Receipt;
using M3.Rendering.Tools;
using M3.WebApiClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
    public delegate void FinishActionHandler();
    public delegate void CleanOrderedItems(bool aNeedRerender = true);

    public class PaymentPanelInfo
    {
        public double anAmount { get; set; }
        public List<OrderedItem> anItemOrdered { get; set; }
        public Processor_Updating_Tips aTipProcessor { get; set; }
        public FinishActionHandler CustomFinishHandler;
        public CleanOrderedItems CustomCleanItemsHandler;
        public FrameworkElement Parent { get; set; }
        public double VerticalOffset = 0;
        public double HorizontalOffset = 0;
        public Ref_Order_Type OrderType = Ref_Order_Type.None;
        public bool IsSplitBillMode { get; set; }
    }

    public class PaymentPanel
    {
        //private OD_List rOrderedItemFrame;
        //private List<OrderedItem> fItemOrdered;
        //private DalHarness rHarness;
        private Popup fPopupFrame;
        //private Processor_Updating_Tips rTipProcessor;
        private PaymentPanelInfo rPanelInfo;

        private Grid fMainFrame;

        private DockPanel PaidListFrame;
        private StackPanel PaidListItems;
        private TextBlock fSum;
        private TextBlock fBalance;
        private double fAmountDue = 0;
        private double fDiscountAmount = 0;
        private double fInitFullAmount;
        //private PaymentInfo TotalBalance;
        private TextBox amount;
        private DockPanel amountPnl;
        private List<BTN_Ref_Payment_Method> allMethods;
        public DAL_EN_OrderDetails Order;
        private GenCalcKeyPad fGenKeyPad;
        private DAL_EN_Tips fTips;
        private Dictionary<int, DAL_EN_Payment> fPaymentLookup;

        private Button cancelBtn;
        private Button VoidBtn;

        private StackPanel fCustomPayment;


        public PaymentPanel(PaymentPanelInfo aPanelInfo)
        {
            try
            {
                fAmountDue = aPanelInfo.anAmount;
                fInitFullAmount = aPanelInfo.anAmount;
                rPanelInfo = aPanelInfo;
                //TotalBalance = anOrderedItemFrame.CalcTotal();
                allMethods = new List<BTN_Ref_Payment_Method>();
                fPaymentLookup = new Dictionary<int, DAL_EN_Payment>();

                //rHarness = rPanelInfo.aHarness;
                //rOrderedItemFrame = anOrderedItemFrame;
                fPopupFrame = new Popup();
                fPopupFrame.Width = 800;
                fPopupFrame.Height = 800;
                fPopupFrame.VerticalOffset = rPanelInfo.VerticalOffset + rPanelInfo.Parent.Height / 2 - fPopupFrame.Height / 2;
                fPopupFrame.HorizontalOffset = rPanelInfo.HorizontalOffset + rPanelInfo.Parent.Width / 2 - fPopupFrame.Width / 2;
                fPopupFrame.Placement = PlacementMode.RelativePoint;
                rPanelInfo.Parent.IsEnabled = false;

                fMainFrame = new Grid();
                ColumnDefinition paidCol = new ColumnDefinition();
                paidCol.Width = new GridLength(3, GridUnitType.Star);

                ColumnDefinition paymentMethodContainerCol = new ColumnDefinition();
                paymentMethodContainerCol.Width = new GridLength(2, GridUnitType.Star);

                ColumnDefinition paymentMethodDetailCol = new ColumnDefinition();
                paymentMethodDetailCol.Width = new GridLength(3, GridUnitType.Star);


                fMainFrame.ColumnDefinitions.Add(paidCol);
                fMainFrame.ColumnDefinitions.Add(paymentMethodContainerCol);
                fMainFrame.ColumnDefinitions.Add(paymentMethodDetailCol);
                fPopupFrame.Child = fMainFrame;


                PaidListFrame = new DockPanel();
                PaidListItems = new StackPanel();
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
            }

        }

        private void InitPaidList()
        {
            try
            {
                Border border = new Border();
                border.Background = new SolidColorBrush(Colors.White);
                border.BorderThickness = new Thickness(1);
                border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
                border.CornerRadius = new CornerRadius(5);
                border.Child = PaidListFrame;

                Grid.SetRow(border, 0);
                Grid.SetColumn(border, 0);
                fMainFrame.Children.Add(border);

                DockPanel.SetDock(PaidListItems, Dock.Top);
                PaidListFrame.Children.Add(PaidListItems);


                Border totalBooder = new Border();
                totalBooder.Background = new SolidColorBrush(Colors.LightGray);
                totalBooder.BorderThickness = new Thickness(1);
                totalBooder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
                totalBooder.CornerRadius = new CornerRadius(5);
                totalBooder.Padding = new Thickness(5);

                Grid totalGrid = new Grid();

                ColumnDefinition totalCol = new ColumnDefinition();
                totalCol.Width = new GridLength(2, GridUnitType.Star);
                ColumnDefinition btnCol = new ColumnDefinition();
                btnCol.Width = new GridLength(2, GridUnitType.Star);

                totalGrid.ColumnDefinitions.Add(totalCol);
                totalGrid.ColumnDefinitions.Add(btnCol);

                RowDefinition gridRow1 = new RowDefinition();
                gridRow1.Height = new GridLength(60);
                totalGrid.RowDefinitions.Add(gridRow1);

                RowDefinition gridRow2 = new RowDefinition();
                gridRow2.Height = new GridLength(60);
                totalGrid.RowDefinitions.Add(gridRow2);


                //will put dockpanel
                fBalance = new TextBlock();
                fBalance.Text = string.Format("Balance: ${0}", fAmountDue);
                fBalance.FontSize = 15;
                fBalance.MinHeight = 50;
                Grid.SetRow(fBalance, 0);
                Grid.SetColumn(fBalance, 0);
                totalGrid.Children.Add(fBalance);

                Button finish = new Button();
                finish.Content = "Finish";
                finish.Click += Finish_Click;
                Grid.SetRow(finish, 0);
                Grid.SetColumn(finish, 1);
                totalGrid.Children.Add(finish);

                Button Finish_Without_Pay = new Button();
                Finish_Without_Pay.Content = "Finish Without Pay";
                Finish_Without_Pay.Click += Finish_Click;
                Finish_Without_Pay.IsEnabled = !rPanelInfo.IsSplitBillMode;
                if (Order != null && Order.STATUS.Value == (int)Ref_Order_Status.NotPaid)
                {
                    Finish_Without_Pay.IsEnabled = false;
                    Finish_Without_Pay.Background = new SolidColorBrush(Colors.Red);
                }
                Grid.SetRow(Finish_Without_Pay, 1);
                Grid.SetColumn(Finish_Without_Pay, 0);
                totalGrid.Children.Add(Finish_Without_Pay);

                Print_Orders_for_Cook cookPrint = new Print_Orders_for_Cook();
                List<PrintInfo> ordersPrinted = new List<PrintInfo>();
                foreach (OrderedItem oi in rPanelInfo.anItemOrdered)
                {
                    ordersPrinted.Add(new PrintInfo() { Count = oi.Count, Menu = oi.GetMenuOrdered(), SubMenu = oi.GetOrderedSubMenus() });
                }

                cookPrint.OrderDetails = Order;
                cookPrint.OrderNumber = Order.ID.Value;
                cookPrint.OrderList = ordersPrinted;

                Button printCook = new Button();
                printCook.Content = "Print for Cook";
                printCook.Click += cookPrint.Print_Click;
                Grid.SetRow(printCook, 1);
                Grid.SetColumn(printCook, 1);
                totalGrid.Children.Add(printCook);

                RowDefinition gridRow3 = new RowDefinition();
                gridRow3.Height = new GridLength(60);
                totalGrid.RowDefinitions.Add(gridRow3);

                Printing_Receipt printReceipt = new Printing_Receipt();
                printReceipt.OrderDetails = Order;
                printReceipt.OrderNumber = Order.ID.Value;
                printReceipt.OrderList = ordersPrinted;

                Button printCumstomer = new Button();
                printCumstomer.Content = "Print for Customer";
                printCumstomer.Click += printReceipt.Print_Click;
                Grid.SetRow(printCumstomer, 2);
                Grid.SetColumn(printCumstomer, 0);
                totalGrid.Children.Add(printCumstomer);

                VoidBtn = new Button();
                VoidBtn.Content = "Void";
                VoidBtn.Height = 60;
                VoidBtn.IsEnabled = !rPanelInfo.IsSplitBillMode;
                VoidBtn.Click += Void_Click;
                Grid.SetRow(VoidBtn, 2);
                Grid.SetColumn(VoidBtn, 1);
                totalGrid.Children.Add(VoidBtn);



                totalBooder.Child = totalGrid;

                DockPanel.SetDock(totalBooder, Dock.Bottom);

                PaidListFrame.Children.Add(totalBooder);
                fSum = new TextBlock();
                DockPanel.SetDock(fSum, Dock.Bottom);
                PaidListFrame.Children.Add(fSum);
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
            }
        }

        private void InitPaymentMethod()
        {
            try
            {
                Border methodBorder = new Border();
                methodBorder.Background = new SolidColorBrush(Colors.White);
                methodBorder.BorderThickness = new Thickness(1);
                methodBorder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
                methodBorder.CornerRadius = new CornerRadius(5);

                DockPanel payMethodpnl = new DockPanel();
                methodBorder.Child = payMethodpnl;
                using (DalHarness harness = new DalHarness())
                {
                    List<DalEntity> paymentMethods = harness.ReadEntities(new DAL_EN_Ref_PaymentMethod(), null);
                    foreach (DalEntity payMethod in paymentMethods)
                    {
                        DAL_EN_Ref_PaymentMethod ref_method = payMethod as DAL_EN_Ref_PaymentMethod;
                        BTN_Ref_Payment_Method btn = new BTN_Ref_Payment_Method(ref_method);
                        Ref_Payment_Method refPayment = (Ref_Payment_Method)ref_method.PKEY.Value;
                        switch (refPayment)
                        {
                            case Ref_Payment_Method.Discount:
                                btn.Click += RenderingDiscountPanel;
                                btn.Margin = new Thickness(0, 30, 0, 0);
                                btn.Background = new SolidColorBrush(Colors.LightGreen);
                                break;
                            case Ref_Payment_Method.StoreCredit:
                                if (rPanelInfo.anItemOrdered.Any(item => StoreCreditManager.IsStoreCreditCategory(item.Menu.ID_CAT.Value)))
                                {
                                    btn.IsEnabled = false;
                                }
                                btn.Click += RenderingStoreCreditPanel;
                                btn.Background = new SolidColorBrush(Colors.Aqua);
                                break;
                            default:
                                btn.Click += ProceedPaymentDetails;
                                break;
                        }

                        DockPanel.SetDock(btn, Dock.Top);
                        payMethodpnl.Children.Add(btn);
                        allMethods.Add(btn);
                    }
                }

                cancelBtn = new Button();
                cancelBtn.Content = "Cancel";
                cancelBtn.Height = 60;
                cancelBtn.Click += Cancel_Click;
                DockPanel.SetDock(cancelBtn, Dock.Bottom);
                payMethodpnl.Children.Add(cancelBtn);

                Button tipsBtn = new Button();
                tipsBtn.Content = "Tip(Cash)";
                tipsBtn.Height = 60;
                tipsBtn.Click += Tip_Click;

                DockPanel.SetDock(tipsBtn, Dock.Bottom);
                payMethodpnl.Children.Add(tipsBtn);

                Button RegUserBtn = new Button();
                RegUserBtn.Content = "Register Contact";
                RegUserBtn.Height = 60;
                RegUserBtn.Click += RegUser_Click;

                DockPanel.SetDock(RegUserBtn, Dock.Bottom);
                payMethodpnl.Children.Add(RegUserBtn);

                TextBox tem = new TextBox();
                DockPanel.SetDock(tem, Dock.Bottom);
                payMethodpnl.Children.Add(tem);

                Grid.SetColumn(methodBorder, 1);
                Grid.SetRow(methodBorder, 0);
                fMainFrame.Children.Add(methodBorder);
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
            }
        }

        private void InitPaymentDetails()
        {
            Border methodBorder = new Border();
            methodBorder.Background = new SolidColorBrush(Colors.White);
            methodBorder.BorderThickness = new Thickness(1);
            methodBorder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            methodBorder.CornerRadius = new CornerRadius(5);

            amountPnl = new DockPanel();
            methodBorder.Child = amountPnl;

            Grid.SetColumn(methodBorder, 2);
            Grid.SetRow(methodBorder, 0);
            fMainFrame.Children.Add(methodBorder);
        }

        private void RenderBasicPaymentDetails()
        {
            amountPnl.Children.Clear();
            amount = new TextBox();
            amount.Text = string.Format("Amount: ${0:0.00}", fAmountDue);
            amount.FontSize = 20;
            amount.Padding = new Thickness(0, 10, 0, 0);
            amount.TextAlignment = TextAlignment.Center;
            amount.IsEnabled = false;

            DockPanel.SetDock(amount, Dock.Top);
            amountPnl.Children.Add(amount);

            //rendering keypad
            fGenKeyPad = new GenCalcKeyPad();
            Grid keypad = fGenKeyPad.RenderKeyPad();
            fGenKeyPad.UpdateAmount += UpdateAmountWithCumtomNumber;

            DockPanel.SetDock(keypad, Dock.Bottom);
            amountPnl.Children.Add(keypad);

            fCustomPayment = new StackPanel();
            DockPanel.SetDock(fCustomPayment, Dock.Top);
            amountPnl.Children.Add(fCustomPayment);

            TextBox temp = new TextBox();
            DockPanel.SetDock(temp, Dock.Bottom);
            amountPnl.Children.Add(temp);
        }


        private void UpdateBalance()
        {
            fBalance.Text = string.Format("Balance: ${0:N2}", fAmountDue);
        }

        private void ProcessTipPanel(double anAmount)
        {
            TextBox item = new TextBox();
            item.Text = string.Format("{0}: ${1}", "Tip", anAmount);
            item.IsEnabled = false;
            item.Height = 40;
            item.FontSize = 20;
            PaidListItems.Children.Add(item);
        }



        private void ProcessPaidItem(double anAmount, BTN_Ref_Payment_Method aMethod)
        {
            TextBox item = new TextBox();
            item.Text = string.Format("{0}: ${1}", aMethod.Entity.DESCRIPTION.Value, anAmount);
            item.IsEnabled = false;
            item.Height = 40;
            item.FontSize = 20;
            PaidListItems.Children.Add(item);
        }


        private void ProcessPaidItem(double anAmount, BTN_Ref_Payment_Method aMethod, int aPaymentKey)
        {
            List<GridInfo> discountGrid = new List<GridInfo>();

            TextBox item = new TextBox();
            item.Text = string.Format("{0}: ${1}", aMethod.Entity.DESCRIPTION.Value, anAmount);
            item.IsEnabled = false;
            item.Height = 40;
            item.FontSize = 15;
            discountGrid.Add(new GridInfo() { Component = item, Width = 2 });
            DAL_EN_Payment paymentEn = new DAL_EN_Payment() { Key = aPaymentKey };
            paymentEn.AMOUNT.Value = anAmount;
            paymentEn.SOURCE_TYPE.Value = (int)aMethod.Entity.PKEY.Value;
            BTN_EntityRemove remove = new BTN_EntityRemove(paymentEn, RemovePaidItem);
            discountGrid.Add(new GridInfo() { Component = remove });

            PaidListItems.Children.Add(Gen_Grid.RenderGrid(discountGrid));
        }

        private async void RemovePaidItem(object sender, RoutedEventArgs e)
        {
            BTN_EntityRemove btn = sender as BTN_EntityRemove;
            Grid parent = btn.Parent as Grid;
            PaidListItems.Children.Remove(parent);
            DAL_EN_Payment paymentEn = btn.Entity as DAL_EN_Payment;
            string discoutAmount = btn.Entity.Fields["AMOUNT"].ValueAsString;
            if (paymentEn.AMOUNT.Value > 0)
            {
                fAmountDue += paymentEn.AMOUNT.Value;
                fAmountDue = Math.Round(fAmountDue, 2, MidpointRounding.ToEven);
                UpdateAmountWithCumtomNumber(fAmountDue);
                UpdateBalance();

                if (paymentEn.SOURCE_TYPE.Value == (int)Ref_Payment_Method.StoreCredit)
                {
                    DAL_EN_Users currentUser = Helper_Users.GetUserByUserKey(Order.ID_USER.Value);
                    WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();
                    var token = await storeCreditManager.GetStoreCreditToken(currentUser.Key);
                    string comments = "User aborted use of store credit";
                    var result = await storeCreditManager.IssueStoreCredit(token, currentUser.Key, paymentEn.AMOUNT.Value, Order.Key, comments);
                    if (result)
                    {
                        using (DalHarness harness = new DalHarness())
                        {
                            Order.TOTAL_AMOUNT.Value += paymentEn.AMOUNT.Value;
                            harness.Update(Order);
                        }
                    }
                }
            }
        }


        private void UpdateAmountWithCumtomNumber(double aCustomAmount)
        {
            amount.Text = string.Format("Amount: ${0:0.00}", aCustomAmount);
        }


        private double AdjustCash(double anAmount)
        {

            return anAmount;
        }


        //create payment and deduct amount from user's store credit
        private async Task<int> ProcessStoreCreditPayment(int anOrderId, double aPayAmount)
        {
            if (Order.ID_USER.Value == DalConst.KEY_UNDEFINED)
            {
                return DalConst.KEY_UNDEFINED;
            }

            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();
                    var tokey = await storeCreditManager.GetStoreCreditToken(Order.ID_USER.Value);

                    var result = await storeCreditManager.UpdateStoreCreditUse(Order.ID_USER.Value, aPayAmount, tokey, anOrderId);
                    if (result != DalConst.KEY_UNDEFINED)
                    {
                        DAL_EN_Payment payment = new DAL_EN_Payment();
                        payment.ParentKey = anOrderId;
                        payment.AMOUNT.Value = aPayAmount;
                        payment.SOURCE_TYPE.Value = (int)Ref_Payment_Method.StoreCredit;
                        payment.DATE.Value = DateTime.Now;

                        harness.Insert(payment);
                    }

                    return result;
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);

                return DalConst.KEY_UNDEFINED;
            }
        }

        private bool ProcessDiscountDalPayment(int anOrderId, double aPayAmount, int aPaymentMethod, BTN_Entity aDiscountType, out int aPaymentKey)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Payment payment = new DAL_EN_Payment();
                payment.ParentKey = anOrderId;
                if (aDiscountType.Entity.Fields.ContainsKey(Discount_Renderer.FLD_ID_EMP))
                {
                    payment.PaymentID.Value = aDiscountType.Entity.Fields[Discount_Renderer.FLD_ID_EMP].ValueAsString;
                }

                FilterOption sourcetypeFilter = new FilterOption() { Field = payment.SOURCE_TYPE, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                sourcetypeFilter.Field.ValueAsString = aPaymentMethod.ToString();

                harness.Read(payment, new List<FilterOption>() { sourcetypeFilter });
                if (payment.Key == DalConst.KEY_UNDEFINED)
                {

                    payment.AMOUNT.Value = aPayAmount;
                    payment.SOURCE_TYPE.Value = aPaymentMethod;
                    payment.ID_SOURCE.Value = aDiscountType.Entity.Key;
                    payment.DATE.Value = Order.DATE.Value;
                    harness.Insert(payment);
                }
                else
                {
                    payment.AMOUNT.Value = aPayAmount;
                    payment.SOURCE_TYPE.Value = aPaymentMethod;
                    payment.ID_SOURCE.Value = aDiscountType.Entity.Key;
                    payment.DATE.Value = Order.DATE.Value;
                    harness.Update(payment);
                }

                fPaymentLookup[aPaymentMethod] = payment;
                aPaymentKey = payment.Key;

                return true;
            }
        }

        private DAL_EN_Payment ProcessDalPayment(int anOrderId, double aPayAmount, int aPaymentMethod, string aPaymentTransactionId)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Payment payment = new DAL_EN_Payment();
                payment.AMOUNT.Value = aPayAmount;
                payment.ID_ORDER.Value = anOrderId;
                payment.SOURCE_TYPE.Value = aPaymentMethod;
                payment.PaymentID.Value = aPaymentTransactionId;
                payment.DATE.Value = Order.DATE.Value;
                harness.Insert(payment);

                fPaymentLookup[aPaymentMethod] = payment;

                return payment;
            }
        }


        private void FinishHandler(object aMethod, double amountPaid, string aPaymentId)
        {
            try
            {
                Application.Current.Dispatcher.Invoke((Action)(() =>
                {
                    try
                    {
                        spinner.IsOpen = false;
                        BTN_Ref_Payment_Method method = aMethod as BTN_Ref_Payment_Method;
                        DAL_EN_Payment paymentEt = ProcessDalPayment(Order.PKEY.Value, amountPaid, method.Entity.PKEY.Value, aPaymentId);
                        ProcessPaidItem(amountPaid, method);
                        fAmountDue -= amountPaid;
                        fGenKeyPad.CustomAmount = 0;
                        if (fAmountDue <= 0.01)
                        {
                            DoFinishProcess();

                            //push tips checking
                            PaymentTipsInfo info = new PaymentTipsInfo()
                            {
                                CountProcessed = 0,
                                OrderDetails = Order,
                                Payment = paymentEt
                            };
                            DoClearAndGoBackToOrderPnl();
                            rPanelInfo.CustomFinishHandler?.Invoke();
                            Thread th = new Thread(new ThreadStart(() => { rPanelInfo.aTipProcessor.AddPayment(info); }));
                            th.Start();
                        }
                        else
                        {
                            ErrorLog.LogMessage($"AmoutPaid ${amountPaid} is less than requested, AmountDue: ${fAmountDue}");
                            ErrorLog.LogMessage($"PaymentId: {aPaymentId}");
                            fMainFrame.IsEnabled = true;
                            UpdateAmountWithCumtomNumber(fAmountDue);
                            UpdateBalance();
                        }
                    }
                    catch (Exception InnerE)
                    {
                        ErrorLog.LogError(InnerE);
                        fMainFrame.IsEnabled = true;
                        UpdateAmountWithCumtomNumber(fAmountDue);
                        UpdateBalance();
                    }
                }));
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
                fPopupFrame.IsEnabled = true;
            }
        }


        ProgressingSpinner spinner;

        private bool IsDebitOrCreditCard(Ref_Payment_Method aPaymentMethod)
        {
            return aPaymentMethod == Ref_Payment_Method.Card || aPaymentMethod == Ref_Payment_Method.Debit;
        }

        private void ProceedPaymentDetails(object sender, RoutedEventArgs e)
        {
            fCustomPayment.Children.Clear();
            BTN_Ref_Payment_Method method = sender as BTN_Ref_Payment_Method;

            //bool paymentResult = false;
            string reason = string.Empty;
            double PayAmount = 0;
            double amountPaid = 0;
            fAmountDue += 0.0049;
            fAmountDue = Math.Round(fAmountDue, 2, MidpointRounding.ToEven);
            try
            {
                if (fGenKeyPad.CustomAmount > 0)
                {
                    PayAmount = (double)fGenKeyPad.CustomAmount;
                }
                else
                {
                    PayAmount = fAmountDue;
                }
                string paymentId = string.Empty;
                if (method.Entity.PKEY.Value == (int)Ref_Payment_Method.Cash)
                {
                    //paymentResult = true;
                    amountPaid = PayAmount;
                    Thread th = new Thread(CashDrawer_Management.OpenCashDrawer);
                    th.Start();

                    double balance = fAmountDue - amountPaid;
                    double payment = fAmountDue <= amountPaid ? fAmountDue : amountPaid;
                    DAL_EN_Payment paymentEt = ProcessDalPayment(Order.PKEY.Value, payment, method.Entity.PKEY.Value, paymentId);
                    ProcessPaidItem(amountPaid > fAmountDue ? fAmountDue : amountPaid, method);
                    fAmountDue = balance;
                    UpdateAmountWithCumtomNumber(balance);
                    UpdateBalance();
                    fGenKeyPad.CustomAmount = 0;
                }
                //for credit or debit card payment
                else if (IsDebitOrCreditCard((Ref_Payment_Method)method.Entity.PKEY.Value))
                {
                    fMainFrame.IsEnabled = false;
                    long amount = (long)((PayAmount * 100000 + 5) / 1000);

                    spinner = new ProgressingSpinner(FinishHandler, method, (double)amount, fMainFrame, Order);
                    spinner.Render();

                    TerminalManagement.Checkout(amount, spinner, out reason);
                    //paymentResult = !string.IsNullOrEmpty(paymentId);
                }
                else if (method.Entity.PKEY.Value <= (int)Ref_Payment_Method.Discount)
                {

                }
                else
                {
                    //for future, this is the plcase to put code for store credit, gift card, loyarty etc..
                    //right now, i'm not accepting it
                    //paymentResult = false;
                }

                //if (paymentResult)
                //{
                //  if (method.Entity.PKEY.Value == (int)Ref_Payment_Method.Cash)
                //  {
                //    //cash
                //    //double balance = TotalBalance.Total - amountPaid;
                //    //DAL_EN_Payment paymentEt = ProcessDalPayment(Order.PKEY.Value, amountPaid, method.Entity.PKEY.Value, paymentId);
                //    //ProcessPaidItem(amountPaid > TotalBalance.Total ? TotalBalance.Total : amountPaid, method);
                //    //TotalBalance.Total = balance;
                //    //UpdateAmountWithCumtomNumber(balance);
                //    //fGenKeyPad.CustomAmount = 0;
                //  }
                //}
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
            }
        }


        private void RenderingDiscountPanel(object sender, RoutedEventArgs e)
        {
            Discount_Renderer discountRenderer = new Discount_Renderer(fPopupFrame, fCustomPayment, fInitFullAmount, Discount_Select_Click);
            discountRenderer.Render();
        }
        private UserAuthentication userAuth;
        private void RenderingStoreCreditPanel(object sender, RoutedEventArgs e)
        {
            userAuth = new UserAuthentication(ProcessStoreCredit_Click, UserAuthenticationCancel_Click, Order);
            userAuth.Init();
            //fMain.IsEnabled = false;
            userAuth.IsOpen = true;
        }

        private async void ProcessStoreCredit_Click(object sender, RoutedEventArgs e)
        {
            //create payment item with store credit requested
            double amount = Convert.ToDouble(sender);
            if (amount > fAmountDue)
            {
                amount = fAmountDue;
            }

            int paymentKey = await ProcessStoreCreditPayment(Order.PKEY.Value, amount);
            if (paymentKey != DalConst.KEY_UNDEFINED)
            {
                using (DalHarness harness = new DalHarness())
                {
                    Order.TOTAL_AMOUNT.Value -= amount;
                    harness.Update(Order);
                }

                DAL_EN_Ref_PaymentMethod method = new DAL_EN_Ref_PaymentMethod();
                method.DESCRIPTION.Value = "Store Credit";
                method.PKEY.Value = (int)Ref_Payment_Method.StoreCredit;
                BTN_Ref_Payment_Method btnpayment = new BTN_Ref_Payment_Method(method);
                ProcessPaidItem(amount, btnpayment, paymentKey);
                double balance = fAmountDue - amount;
                fAmountDue = balance;
                UpdateAmountWithCumtomNumber(balance);
                UpdateBalance();
                userAuth.IsOpen = false;
            }
        }

        private void UserAuthenticationCancel_Click(object sender, RoutedEventArgs e)
        {
            userAuth.IsOpen = false;
        }



        private void Discount_Select_Click(object aSender, RoutedEventArgs e)
        {
            BTN_Entity btn = aSender as BTN_Entity;
            if (btn != null)
            {
                DalField_Float amount = btn.Entity.Fields["Amount"] as DalField_Float;
                if (amount == null)
                {
                    amount = new DalField_Float("Amount") { Value = 0 };
                }
                int paymentKey;
                bool result = ProcessDiscountDalPayment(Order.PKEY.Value, amount.Value, (int)Ref_Payment_Method.Discount, btn, out paymentKey);
                if (result)
                {
                    BTN_Ref_Payment_Method btnpayment = new BTN_Ref_Payment_Method((DAL_EN_Ref_PaymentMethod)btn.Entity);
                    ProcessPaidItem(amount.Value, btnpayment, paymentKey);
                    double balance = fAmountDue - amount.Value;
                    fDiscountAmount += amount.Value;
                    fAmountDue = balance;
                    UpdateAmountWithCumtomNumber(balance);
                    UpdateBalance();
                }
            }
        }

        private void ClearOrderPanel()
        {
            rPanelInfo.CustomCleanItemsHandler?.Invoke();
            //rOrderedItemFrame.ClearEntireOrderedItems();
            //rOrderedItemFrame.fOrderedListPanel.Children.Clear();
            //rOrderedItemFrame.OrderedItems.Clear();
            //Order = null;
            //rOrderedItemFrame.fOrder = null;
            //rOrderedItemFrame.DeliveryNumber = string.Empty;
            //rOrderedItemFrame.UpdateNotificationStatus();
            //rOrderedItemFrame.CalcTotal();
        }

        private void GoBackToOrderPnl()
        {
            rPanelInfo.Parent.IsEnabled = true;
            fPopupFrame.IsOpen = false;
        }


        private void ProcessTips(string PaymentType, double anAmount)
        {
            anAmount = anAmount < 0 ? anAmount * -1 : anAmount;
            fTips = new DAL_EN_Tips();
            fTips.ID_ORDER.Value = Order.Key;
            fTips.AMOUNT.Value = anAmount;
            fTips.DATE.Value = Order.DATE.Value;

            int paymentType = 0;

            using (DalHarness harness = new DalHarness())
            {
                if (PaymentType.Contains("Cash"))
                {
                    paymentType = (int)Ref_Payment_Method.Cash;
                    fTips.ID_PAYMENT.Value = fPaymentLookup.ContainsKey(paymentType) ? fPaymentLookup[paymentType].Key : DalConst.KEY_UNDEFINED;
                    harness.Insert(fTips);
                    Order.ID_TIP.Value = fTips.Key;
                    harness.Update(Order);
                    ProcessTipPanel(anAmount);
                }
            }
        }

        private UserRegisterLookupPanel UserRegisterPanel;

        private void RegUser_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            UserRegisterPanel = new UserRegisterLookupPanel(Finish_Reg_Click, Cancel_Reg_Click, Order);
            UserRegisterPanel.Init();
            fPopupFrame.IsEnabled = false;
            UserRegisterPanel.IsOpen = true;
        }

        private void Finish_Reg_Click(object aSender, RoutedEventArgs e)
        {
            fPopupFrame.IsEnabled = true;
            UserRegisterPanel.IsOpen = false;

            //store user to orderdetails
            string contactNumber = UserRegisterPanel.ContactNumber;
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

                Order.ID_USER.Value = enUser.Key;
                harness.Update(Order);
            }

            //rOrderedItemFrame.UpdateNotificationStatus();
        }

        private void Cancel_Reg_Click(object aSender, RoutedEventArgs e)
        {
            fPopupFrame.IsEnabled = true;
            UserRegisterPanel.IsOpen = false;
            //store user to orderdetails

            //rOrderedItemFrame.UpdateNotificationStatus();
        }

        private void Tip_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (fAmountDue >= 0)
                return;

            double tip = 0;
            if (fGenKeyPad.CustomAmount == 0 && fAmountDue != 0)
            {
                tip = fAmountDue;
            }
            else
            {
                tip = (double)fGenKeyPad.CustomAmount;
            }

            if (tip < 0)
                tip = tip * -1;

            ProcessTips(btn.Content.ToString(), tip);
            double balance = fAmountDue + tip;
            UpdateAmountWithCumtomNumber(balance);
            fGenKeyPad.CustomAmount = 0;
        }


        private List<PrintInfo> GenOderInfoForPrint(List<OrderedItem> anItemsOrdered)
        {
            try
            {
                List<PrintInfo> ordersPrinted = new List<PrintInfo>();
                foreach (OrderedItem oi in anItemsOrdered)
                {
                    ordersPrinted.Add(new PrintInfo() { Count = oi.Count, Menu = oi.GetMenuOrdered(), SubMenu = oi.GetOrderedSubMenus() });
                }

                ordersPrinted.Sort((T1, T2) => T1.Menu.ID_CAT.Value.CompareTo(T2.Menu.ID_CAT.Value));

                return ordersPrinted;
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
                return new List<PrintInfo>();
            }
        }
        private void PrintOrderForManagement(List<OrderedItem> anItemsOrdered)
        {
            try
            {
                List<PrintInfo> ordersPrinted = GenOderInfoForPrint(anItemsOrdered);

                Process_Printing pr = new Process_Printing();
                pr.DiscountAmount = fDiscountAmount;
                pr.PrintForManagement(ordersPrinted, Order, null);
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
            }
        }

        private void UpdateOrderDetails(Ref_Order_Status aStatus)
        {
            using (DalHarness harness = new DalHarness())
            {
                if (!rPanelInfo.IsSplitBillMode)
                {
                    Order.STATUS.Value = (int)aStatus;
                    harness.Update(Order);
                }
            }
        }

        private void UpdateDeliveryOrderDetails(Ref_Order_Status aStatus)
        {
            using (DalHarness harness = new DalHarness())
            {
                //Order.TAX.Value = 0;
                Order.STATUS.Value = (int)aStatus;
                harness.Update(Order);
            }
        }

        private void DoClearAndGoBackToOrderPnl()
        {
            ClearOrderPanel();
            GoBackToOrderPnl();
        }

        private void DoFinishProcess()
        {
            UpdateOrderDetails(Ref_Order_Status.FinishPayment);
            IssueStoreCredit();
            PrintOrderForManagement(rPanelInfo.anItemOrdered);
        }

        private async void IssueStoreCredit()
        {
            var storeCredits = rPanelInfo.anItemOrdered.Where(item => StoreCreditManager.IsStoreCreditCategory(item.Menu.ID_CAT.Value));
            if (storeCredits.Count() > 0)
            {
                var localUser = Helper_Users.GetLocalUsersByKey(Order.ID_USER.Value);
                DAL_EN_Users webUser = Helper_Users.GetUserByContactFromAPI(localUser.CONTACT.Value);
                if (webUser.Key == DalConst.KEY_UNDEFINED)
                {
                    webUser = Helper_Users.CreateUserFromAPIByContact(localUser.CONTACT.Value);
                }

                WebApi_StoreCreditManager webApi_StoreCredit = new WebApi_StoreCreditManager();
                foreach (var item in storeCredits)
                {
                    var token = await webApi_StoreCredit.GetStoreCreditToken(webUser.Key);
                    var storeCreditValue = CalculateStoreCredit(item);
                    var result = await webApi_StoreCredit.IssueStoreCredit(token, webUser.Key, storeCreditValue, Order.Key, string.Empty);
                }
            }
        }

        private double CalculateStoreCredit(OrderedItem storeCreditItem)
        {
            double price = storeCreditItem.Menu.PRICE.Value;
            var percentage = storeCreditItem.GetOrderedSubMenus().FirstOrDefault();
            if (percentage != null)
            {
                double additionalPrice = price * percentage.PRICE.Value * 0.01;
                price += additionalPrice;
            }

            price = Math.Round(price, 2, MidpointRounding.ToEven);

            return price;
        }

        //finish order by printing custom receipt and print order items to cook 
        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (btn.Content.ToString().Equals("Finish"))
            {
                using (DalHarness harness = new DalHarness())
                {
                    if (fAmountDue <= 0)
                    {
                        DoFinishProcess();
                        DoClearAndGoBackToOrderPnl();
                    }
                    else if (rPanelInfo.OrderType == Ref_Order_Type.Delievery)
                    {
                        UpdateDeliveryOrderDetails(Ref_Order_Status.FinishPayment);
                        Processor_Transaction_Fees.ProcessDalDeliveryTransactionFee(Order.PKEY.Value, Order.AMOUNT.Value, Order.DELIVERY_TYPE.Value, Order.DATE.Value);
                        PrintOrderForManagement(rPanelInfo.anItemOrdered);
                        ClearOrderPanel();
                        GoBackToOrderPnl();
                    }
                }

                rPanelInfo.CustomFinishHandler?.Invoke();
            }
            else if (btn.Content.ToString().Equals("Finish Without Pay"))
            {
                if (Order.STATUS.Value != (int)Ref_Order_Status.NotPaid)
                {
                    UpdateOrderDetails(Ref_Order_Status.NotPaid);
                    PrintOrderForManagement(rPanelInfo.anItemOrdered);
                }
                ClearOrderPanel();
                GoBackToOrderPnl();
            }
        }


        private void PrintForVoid(List<OrderedItem> anItemsOrdered)
        {
            List<PrintInfo> ordersPrinted = GenOderInfoForPrint(anItemsOrdered);

            Process_Printing pr = new Process_Printing();
            pr.PrintForCook(ordersPrinted, Order, null);
        }

        private async void Void_Click(object sender, RoutedEventArgs e)
        {
            if (Authorization_Keypad.IsAuthorized(fGenKeyPad.CustomAmount.ToString().Replace(".", ""), KeyPadMode.Default))
            {
                using (DalHarness harness = new DalHarness())
                {
                    if (Order != null && Order.Key != DalConst.KEY_UNDEFINED)
                    {
                        Order.STATUS.Value = (int)Ref_Order_Status.Void;
                        harness.Update(Order);
                        PrintForVoid(rPanelInfo.anItemOrdered);
                    }
                }
                BLP_ProcessOrderDetails process = new BLP_ProcessOrderDetails();
                process.RemoveExistingStoreCreditUsed(Order.Key, Order.ID_USER.Value);
                DoClearAndGoBackToOrderPnl();
            }
            else
            {
                VoidBtn.Content = "Check with Manager";
                VoidBtn.Background = new SolidColorBrush(Colors.Red);
            }
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            double code = (double)fGenKeyPad.CustomAmount * 100;
            if (Authorization_Keypad.IsAuthorized(code.ToString(), KeyPadMode.Default))
            {
                BLP_ProcessOrderDetails process = new BLP_ProcessOrderDetails();
                process.RemoveExistingStoreCreditUsed(Order.Key, Order.ID_USER.Value);
                GoBackToOrderPnl();
            }
            else
            {
                cancelBtn.Content = "Check with Manager";
                cancelBtn.Background = new SolidColorBrush(Colors.Red);
            }
        }

        public void Render()
        {
            //Coupon input with lookup
            //look should be searchable by name or phone number
            //have to verify user by phone
            //ComboBox 

            //payment methods in dropdown
            InitPaidList();
            InitPaymentMethod();
            InitPaymentDetails();
            RenderBasicPaymentDetails();

            fPopupFrame.IsOpen = true;
        }

    }
}
