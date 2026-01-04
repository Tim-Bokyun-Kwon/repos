using M3.CreditCardTerminal;
using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Printing.Receipt;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
  public class PaymentPanel
  {
    private OD_List rOrderedItemFrame;
    private DalHarness rHarness;
    private Popup fPopupFrame;

    private Grid fMainFrame;

    private DockPanel PaidListFrame;
    private StackPanel PaidListItems;
    private TextBlock fSum;
    private TextBlock fBalance;
    private PaymentInfo TotalBalance;
    private TextBox amount;
    private DockPanel amountPnl;
    private List<BTN_Ref_Payment_Method> allMethods;
    public DAL_EN_OrderDetails Order;
    private GenCalcKeyPad fGenKeyPad;
    private DAL_EN_Tips fTips;

    private Button cancelBtn;
    private Button VoidBtn;


    public PaymentPanel(DalHarness aHarness, OD_List anOrderedItemFrame)
    {
      TotalBalance = anOrderedItemFrame.CalcTotal();
      allMethods = new List<BTN_Ref_Payment_Method>();

      rHarness = aHarness;
      rOrderedItemFrame = anOrderedItemFrame;
      fPopupFrame = new Popup();
      fPopupFrame.Width = 800;
      fPopupFrame.Height = 800;
      fPopupFrame.VerticalOffset = rOrderedItemFrame.Main.Top + rOrderedItemFrame.Main.Height / 2 - fPopupFrame.Height / 2;
      fPopupFrame.HorizontalOffset = rOrderedItemFrame.Main.Left + rOrderedItemFrame.Main.Width / 2 - fPopupFrame.Width / 2;
      fPopupFrame.Placement = PlacementMode.RelativePoint;
      rOrderedItemFrame.Main.IsEnabled = false;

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

    private void InitPaidList()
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
      fBalance.Text = string.Format("Balance: ${0}", TotalBalance.Total);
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
      if (Order != null && Order.STATUS.Value == (int)Ref_Order_Status.NotPaid)
      {
        Finish_Without_Pay.IsEnabled = false;
        Finish_Without_Pay.Background = new SolidColorBrush(Colors.Red);
      }
      Grid.SetRow(Finish_Without_Pay, 1);
      Grid.SetColumn(Finish_Without_Pay, 0);
      totalGrid.Children.Add(Finish_Without_Pay);

      Print_Orders_for_Cook cookPrint = new Print_Orders_for_Cook(rHarness);
      List<PrintInfo> ordersPrinted = new List<PrintInfo>();
      foreach (OrderedItem oi in rOrderedItemFrame.OrderedItems.Values)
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

      Printing_Receipt printReceipt = new Printing_Receipt(rHarness);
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

    private void InitPaymentMethod()
    {
      Border methodBorder = new Border();
      methodBorder.Background = new SolidColorBrush(Colors.White);
      methodBorder.BorderThickness = new Thickness(1);
      methodBorder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
      methodBorder.CornerRadius = new CornerRadius(5);

      DockPanel payMethodpnl = new DockPanel();
      methodBorder.Child = payMethodpnl;
      List<DalEntity> paymentMethods = rHarness.ReadEntities(new DAL_EN_Ref_PaymentMethod(), null);
      foreach (DalEntity payMethod in paymentMethods)
      {
        DAL_EN_Ref_PaymentMethod ref_method = payMethod as DAL_EN_Ref_PaymentMethod;
        BTN_Ref_Payment_Method btn = new BTN_Ref_Payment_Method(ref_method);
        btn.Click += ProceedPaymentDetails;

        DockPanel.SetDock(btn, Dock.Top);
        payMethodpnl.Children.Add(btn);
        allMethods.Add(btn);
      }

      //Button cancelBtn = new Button();
      //cancelBtn.Content = "Cancel";
      //cancelBtn.Height = 60;
      //cancelBtn.Click += Cancel_Click;

      //DockPanel.SetDock(cancelBtn, Dock.Bottom);
      //payMethodpnl.Children.Add(cancelBtn);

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

      //Button tipsDebitBtn = new Button();
      //tipsDebitBtn.Content = "Tip(Debit)";
      //tipsDebitBtn.Height = 60;
      //tipsDebitBtn.Click += Tip_Click;

      //DockPanel.SetDock(tipsDebitBtn, Dock.Bottom);
      //payMethodpnl.Children.Add(tipsDebitBtn);

      //Button tipsCardBtn = new Button();
      //tipsCardBtn.Content = "Tip(Card)";
      //tipsCardBtn.Height = 60;
      //tipsCardBtn.Click += Tip_Click;

      //DockPanel.SetDock(tipsCardBtn, Dock.Bottom);
      //payMethodpnl.Children.Add(tipsCardBtn);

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
      amount.Text = string.Format("Amount: ${0:0.00}", TotalBalance.Total);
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

      TextBox temp = new TextBox();
      DockPanel.SetDock(temp, Dock.Bottom);
      amountPnl.Children.Add(temp);
    }


    private void UpdateBalance()
    {
      fBalance.Text = string.Format("Balance: ${0}", TotalBalance.Total);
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

    private void UpdateAmountWithCumtomNumber(double aCustomAmount)
    {
      amount.Text = string.Format("Amount: ${0:0.00}", aCustomAmount);
    }


    private double AdjustCash(double anAmount)
    {

      return anAmount;
    }


    private DAL_EN_Payment ProcessDalPayment(int anOrderId, double aPayAmount, int aPaymentMethod, string aPaymentTransactionId)
    {
      DAL_EN_Payment payment = new DAL_EN_Payment();
      payment.AMOUNT.Value = aPayAmount;
      payment.ID_ORDER.Value = anOrderId;
      payment.SOURCE_TYPE.Value = aPaymentMethod;
      payment.PaymentID.Value = aPaymentTransactionId;
      rHarness.Insert(payment);

      return payment;
    }


    private void ProceedPaymentDetails(object sender, RoutedEventArgs e)
    {
      BTN_Ref_Payment_Method method = sender as BTN_Ref_Payment_Method;

      bool paymentResult = false;
      string reason = string.Empty;
      double PayAmount = 0;
      double amountPaid = 0;
      try
      {
        if (fGenKeyPad.CustomAmount > 0)
        {
          PayAmount = (double)fGenKeyPad.CustomAmount;
        }
        else
        {
          PayAmount = TotalBalance.Total;
        }
        string paymentId = string.Empty;
        if (method.Entity.PKEY.Value == (int)Ref_Payment_Method.Cash)
        {
          paymentResult = true;
          amountPaid = PayAmount;
          Thread th = new Thread(CashDrawer_Management.OpenCashDrawer);
          th.Start();
        }
        //for credit or debit card payment
        else if (method.Entity.PKEY.Value <= (int)Ref_Payment_Method.Debit)
        {
          fMainFrame.IsEnabled = false;
          long amount = (long)((PayAmount * 100000 + 5) / 1000);
          paymentId = TerminalManagement.Checkout(amount, out reason);

          paymentResult = !string.IsNullOrEmpty(paymentId);
          fMainFrame.IsEnabled = true;
        }
        else if (method.Entity.PKEY.Value <= (int)Ref_Payment_Method.Discount)
        {

        }
        else
        {
          //for future, this is the plcase to put code for store credit, gift card, loyarty etc..
          //right now, i'm not accepting it
          paymentResult = false;
        }

        if (paymentResult)
        {
          if (method.Entity.PKEY.Value != (int)Ref_Payment_Method.Cash)
          {
            if (!string.IsNullOrEmpty(paymentId) && TerminalManagement.GetAmountPaid(paymentId, out amountPaid))
            {
              DAL_EN_Payment paymentEt = ProcessDalPayment(Order.PKEY.Value, amountPaid, method.Entity.PKEY.Value, paymentId);
              ProcessPaidItem(amountPaid, method);
              TotalBalance.Total -= amountPaid;
              fGenKeyPad.CustomAmount = 0;
              if (TotalBalance.Total <= 0.01)
              {
                DoFinishProcess();

                //push tips checking
                PaymentTipsInfo info = new PaymentTipsInfo()
                {
                  CountProcessed = 0,
                  OrderDetails = Order.Clone() as DAL_EN_OrderDetails,
                  Payment = paymentEt
                };
                rOrderedItemFrame.TipsProcessor.AddPayment(info);

                DoClearAndGoBackToOrderPnl();

                return;
              }
            }
          }
          else
          {
            //cash
            double balance = TotalBalance.Total - amountPaid;
            DAL_EN_Payment paymentEt = ProcessDalPayment(Order.PKEY.Value, amountPaid, method.Entity.PKEY.Value, paymentId);
            ProcessPaidItem(amountPaid > TotalBalance.Total ? TotalBalance.Total : amountPaid, method);
            TotalBalance.Total = balance;
            UpdateAmountWithCumtomNumber(balance);
            fGenKeyPad.CustomAmount = 0;
          }
        }
      }
      catch (Exception ee)
      {
        ee.ToString();
      }
      finally
      {
        fMainFrame.IsEnabled = true;
      }
    }

    private void ClearOrderPanel()
    {
      rOrderedItemFrame.ClearEntireOrderedItems();
      //rOrderedItemFrame.fOrderedListPanel.Children.Clear();
      //rOrderedItemFrame.OrderedItems.Clear();
      Order = null;
      //rOrderedItemFrame.fOrder = null;
      //rOrderedItemFrame.DeliveryNumber = string.Empty;
      //rOrderedItemFrame.UpdateNotificationStatus();
      //rOrderedItemFrame.CalcTotal();
    }

    private void GoBackToOrderPnl()
    {
      rOrderedItemFrame.Main.IsEnabled = true;
      fPopupFrame.IsOpen = false;
    }


    private void ProcessTips(string PaymentType, double anAmount)
    {
      anAmount = anAmount < 0 ? anAmount * -1 : anAmount;
      fTips = new DAL_EN_Tips();
      fTips.ID_ORDER.Value = Order.Key;
      fTips.AMOUNT.Value = anAmount;

      int paymentType = 0;
      if (PaymentType.Contains("Cash"))
      {
        paymentType = (int)Ref_Payment_Method.Cash;
        fTips.ID_PAYMENT.Value = paymentType;
        rHarness.Insert(fTips);
        Order.ID_TIP.Value = fTips.Key;
        rHarness.Update(Order);
        ProcessTipPanel(anAmount);
      }
    }

    private UserRegisterLookupPanel UserRegisterPanel;

    private void RegUser_Click(object sender, RoutedEventArgs e)
    {
      Button btn = sender as Button;
      UserRegisterPanel = new UserRegisterLookupPanel(Finish_Reg_Click, Cancel_Reg_Click, rHarness, Order);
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

      DAL_EN_Users enUser = rHarness.Read(user, filters) as DAL_EN_Users;

      if (enUser.Key == DalConst.KEY_UNDEFINED)
      {
        user.CONTACT.Value = contactNumber;
        rHarness.Insert(user);
        enUser = user;
      }

      Order.ID_USER.Value = enUser.Key;
      rHarness.Update(Order);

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
      if (TotalBalance.Total >= 0)
        return;

      double tip = 0;
      if (fGenKeyPad.CustomAmount == 0 && TotalBalance.Total != 0)
      {
        tip = TotalBalance.Total;
      }
      else
      {
        tip = (double)fGenKeyPad.CustomAmount;
      }

      if (tip < 0)
        tip = tip * -1;

      ProcessTips(btn.Content.ToString(), tip);
      double balance = TotalBalance.Total + tip;
      UpdateAmountWithCumtomNumber(balance);
      fGenKeyPad.CustomAmount = 0;
    }


    private List<PrintInfo> GenOderInfoForPrint(OD_List anOrderedItemFrame)
    {
      List<PrintInfo> ordersPrinted = new List<PrintInfo>();
      foreach (OrderedItem oi in anOrderedItemFrame.OrderedItems.Values)
      {
        ordersPrinted.Add(new PrintInfo() { Count = oi.Count, Menu = oi.GetMenuOrdered(), SubMenu = oi.GetOrderedSubMenus() });
      }

      ordersPrinted.Sort((T1, T2) => T1.Menu.ID_CAT.Value.CompareTo(T2.Menu.ID_CAT.Value));

      return ordersPrinted;
    }

    private List<DalEntity> GetPrinters()
    {
      return rHarness.ReadEntities(new DAL_EN_Ref_Printer());
    }

    private void PrintOrderForManagement(OD_List anOrderedItemFrame)
    {
      List<PrintInfo> ordersPrinted = GenOderInfoForPrint(anOrderedItemFrame);

      List<DalEntity> printers = GetPrinters();
      Process_Printing pr = new Process_Printing(rHarness);
      pr.PrintForManagement(ordersPrinted, printers, Order);
    }

    private void UpdateOrderDetails(Ref_Order_Status aStatus)
    {
      Order.STATUS.Value = (int)aStatus;
      rHarness.Update(Order);
    }

    private void UpdateDeliveryOrderDetails(Ref_Order_Status aStatus)
    {
      //Order.TAX.Value = 0;
      Order.STATUS.Value = (int)aStatus;
      rHarness.Update(Order);
    }

    private void DoClearAndGoBackToOrderPnl()
    {
      ClearOrderPanel();
      GoBackToOrderPnl();
    }

    private void DoFinishProcess()
    {
      if (Order.STATUS.Value != (int)Ref_Order_Status.NotPaid)
      {
        UpdateOrderDetails(Ref_Order_Status.FinishPayment);
        PrintOrderForManagement(rOrderedItemFrame);
      }
      else
      {
        UpdateOrderDetails(Ref_Order_Status.FinishPayment);
      }
    }


    //finish order by printing custom receipt and print order items to cook 
    private void Finish_Click(object sender, RoutedEventArgs e)
    {
      Button btn = sender as Button;
      if (btn.Content.ToString().Equals("Finish"))
      {
        if (TotalBalance.Total <= 0)
        {
          DoFinishProcess();
          DoClearAndGoBackToOrderPnl();
        }
        else if (rOrderedItemFrame.OrderType == Ref_Order_Type.Delievery)
        {
          UpdateDeliveryOrderDetails(Ref_Order_Status.FinishPayment);
          Processor_Transaction_Fees.ProcessDalDeliveryTransactionFee(Order.PKEY.Value, Order.TOTAL_AMOUNT.Value, (Ref_Deliverty_Type)Order.DELIVERY_TYPE.Value, rHarness);
          PrintOrderForManagement(rOrderedItemFrame);
          ClearOrderPanel();
          GoBackToOrderPnl();
        }
      }
      else if (btn.Content.ToString().Equals("Finish Without Pay"))
      {
        if (Order.STATUS.Value != (int)Ref_Order_Status.NotPaid)
        {
          UpdateOrderDetails(Ref_Order_Status.NotPaid);
          PrintOrderForManagement(rOrderedItemFrame);
        }
        ClearOrderPanel();
        GoBackToOrderPnl();
      }
    }

    private void ProcessOrderItems()
    {
      foreach (OrderedItem item in rOrderedItemFrame.OrderedItems.Values)
      {
        DAL_EN_Order_Item orderItem = new DAL_EN_Order_Item();
        orderItem.ID_ORDER.Value = Order.PKEY.Value;
        orderItem.ID_MENU.Value = item.GetMenuOrdered().PKEY.Value;
        orderItem.QUANTITY.Value = item.Count;

        rHarness.Insert(orderItem);
        foreach (DAL_EN_Sub_Menu subMenuItem in item.GetOrderedSubMenus())
        {
          DAL_EN_Sub_Order_Item subOrderItem = new DAL_EN_Sub_Order_Item();
          subOrderItem.ID_ORDER_ITEM.Value = orderItem.PKEY.Value;
          subOrderItem.ID_SUB_MENU.Value = subMenuItem.PKEY.Value;
        }
      }
    }

    //private void PrintCustomerReceipt(OD_List anOrderedItemFrame)
    //{

    //}

    private void PrintForVoid(OD_List anOrderedItemFrame)
    {
      List<PrintInfo> ordersPrinted = GenOderInfoForPrint(anOrderedItemFrame);

      List<DalEntity> printers = GetPrinters();
      Process_Printing pr = new Process_Printing(rHarness);
      pr.PrintForCook(ordersPrinted, printers, Order);
    }

    private void Void_Click(object sender, RoutedEventArgs e)
    {
      if (Authorization_Keypad.IsAuthorized(fGenKeyPad.CustomAmount.ToString().Replace(".", ""), false))
      {
        if (Order != null && Order.Key != DalConst.KEY_UNDEFINED)
        {
          Order.STATUS.Value = (int)Ref_Order_Status.Void;
          rHarness.Update(Order);
          PrintForVoid(rOrderedItemFrame);
        }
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
      if (Authorization_Keypad.IsAuthorized(code.ToString(), false))
      {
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
