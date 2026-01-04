using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Printing.Receipt;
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
  public class OD_List
  {
    private static DateTime fOrderNumberDate;
    public static int OrderNumber;
    public Processor_Updating_Tips TipsProcessor { get; set; }
    public InitMenuCategory MenuInit;

    public DockPanel fFrame;
    public StackPanel fOrderedListPanel;
    private Grid fOrderTypePnl;
    private Dictionary<int, DAL_EN_Menu> fMenusLookup;
    private Dictionary<int, int> fCountLookup;
    private TextBlock fSum;
    public Dictionary<string, OrderedItem> OrderedItems { get; private set; }
    private TextBlock fTotal;
    public Window Main;
    private DalHarness rHarness;
    public DAL_EN_CashTrack CashTrack { get; set; }
    public DAL_EN_OrderDetails fOrder;
    public Ref_Order_Type OrderType { get; set; }
    public Ref_Deliverty_Type? DeliveryType { get; set; }
    public string DeliveryNumber = string.Empty;
    public Button NotificationService { get; set; }
    public Button RegisterID { get; set; }
    private Border orderTypeBorder;
    private ComboBox deliveryCmb;
    private ComboBox fOrderTypeCmb;
    public MainOrderingPageRenderHandler RerenderHandler { get; set; }
    private static Brush DefaultBackGround;

    static OD_List()
    {
      OrderNumber = 0;
      fOrderNumberDate = DateTime.Today;
      DefaultBackGround = new Button().Background;
    }

    private void InitOrderNumber(DalHarness aHarness)
    {
      DAL_EN_OrderDetails orderDetail = new DAL_EN_OrderDetails();
      FilterOption opToday = new FilterOption();
      opToday.Field = orderDetail.DATE;
      opToday.Field.ValueAsString = DateTime.Today.ToString();
      opToday.Operator = FieldOperator.GraterThanEqual;
      opToday.OPBefore = FieldOperator.And;

      List<FilterOption> filters = new List<FilterOption>();
      filters.Add(opToday);

      int maxOrderNumber = 0;
      List<DalEntity> orderedItemsToday = aHarness.ReadEntities(orderDetail, filters);
      if (orderedItemsToday.Count > 0)
      {
        foreach (DalEntity en in orderedItemsToday)
        {
          DAL_EN_OrderDetails od = en as DAL_EN_OrderDetails;
          if (maxOrderNumber < od.ID.Value)
          {
            maxOrderNumber = od.ID.Value;
          }
        }

        OrderNumber = maxOrderNumber;
      }
      else
      {
        OrderNumber = 0;
      }
    }

    public OD_List(Window aMainWindow, DalHarness aHarness)
    {
      rHarness = aHarness;

      Main = aMainWindow;
    }

    private void GenDeliveryCombo()
    {
      deliveryCmb = new ComboBox();
      List<string> types = new List<string>();
      foreach (string name in Enum.GetNames(typeof(Ref_Deliverty_Type)))
      {
        types.Add(name);
      }
      deliveryCmb.ItemsSource = types;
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
        if (name == Ref_Order_Type.None.ToString())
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


      //will put dockpanel
      fTotal = new TextBlock();
      fTotal.Text = "Total:";
      fTotal.FontSize = 15;
      fTotal.MinHeight = 50;
      Grid.SetRow(fTotal, 0);
      Grid.SetColumn(fTotal, 0);
      totalGrid.Children.Add(fTotal);

      Button finish = new Button();
      finish.Content = "Place Order";
      finish.Click += PlaceOrder;
      Grid.SetRow(finish, 0);
      Grid.SetColumn(finish, 1);
      totalGrid.Children.Add(finish);

      totalBooder.Child = totalGrid;

      DockPanel.SetDock(totalBooder, Dock.Bottom);

      fFrame.Children.Add(scViewer);

      fFrame.Children.Add(totalBooder);

      fSum = new TextBlock();
      DockPanel.SetDock(fSum, Dock.Bottom);
      fFrame.Children.Add(fSum);

      fMenusLookup = new Dictionary<int, DAL_EN_Menu>();
      fCountLookup = new Dictionary<int, int>();
      InitOrderNumber(rHarness);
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
        Ref_Deliverty_Type delType;
        if (Enum.TryParse(deliveryName, out delType))
        {
          if (DeliveryType.HasValue && DeliveryType != delType)
          {
            ClearEntireOrderedItems();
          }
          DeliveryType = delType;
          MenuInit?.Invoke(fOrder);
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
      double subTotal = 0;
      foreach (OrderedItem item in OrderedItems.Values)
      {
        subTotal += item.Price;
      }
      double hst = Math.Round(subTotal * Processor_Transaction_Fees.TaxRate, 2, MidpointRounding.ToEven);
      double grandTotal = subTotal + hst;

      PaymentInfo result = new PaymentInfo();
      result.Amount = subTotal;
      result.Tax = hst;
      result.Tips = 0;
      fTotal.Text = string.Format("Sub Total:\t\t${0:.##}\nHST(13%):\t\t${1:.##}\nTotal:\t\t\t${2:.##}", subTotal, hst, grandTotal);

      return result;
    }


    private int GetOrderNumber()
    {
      TimeSpan timeDiff = DateTime.Today - fOrderNumberDate;
      if (timeDiff.Days > 0)
      {
        fOrderNumberDate = DateTime.Today;
        OrderNumber = 0;
      }

      return ++OrderNumber;
    }

    private void DeleteExistingOrderItems(DAL_EN_OrderDetails anOrderDetails)
    {
      if (anOrderDetails != null && anOrderDetails.Key != DalConst.KEY_UNDEFINED)
      {
        List<DalEntity> orderItems = rHarness.ReadEntities(new DAL_EN_Order_Item() { ParentKey = anOrderDetails.Key });
        foreach (DalEntity enItem in orderItems)
        {
          DAL_EN_Order_Item item = enItem as DAL_EN_Order_Item;

          DAL_EN_Sub_Order_Item subItem = new DAL_EN_Sub_Order_Item() { ParentKey = item.Key };
          rHarness.Delete(subItem);

          rHarness.Delete(item);
        }
      }
    }

    private void InsertOrderItems()
    {
      if (fOrder != null)
      {
        DeleteExistingOrderItems(fOrder);
        foreach (OrderedItem oitem in OrderedItems.Values)
        {
          DAL_EN_Order_Item item = new DAL_EN_Order_Item();
          item.ID_ORDER.Value = fOrder.PKEY.Value;
          item.ID_MENU.Value = oitem.Menu.PKEY.Value;
          item.QUANTITY.Value = oitem.Count;

          rHarness.Insert(item);
          foreach (DAL_EN_Sub_Menu subMenu in oitem.SelectedSubMenu)
          {
            DAL_EN_Sub_Order_Item subItem = new DAL_EN_Sub_Order_Item();
            subItem.ID_ORDER_ITEM.Value = item.PKEY.Value;
            subItem.ID_SUB_MENU.Value = subMenu.PKEY.Value;
            subItem.QUANTITY.Value = 1;

            rHarness.Insert(subItem);
          }
        }
      }
    }

    private void CreateOrderDetails()
    {
      PaymentInfo payInfo = CalcTotal();
      if (fOrder == null)
      {
        fOrder = new DAL_EN_OrderDetails();
        fOrder.ID_ORDER_TYPE.Value = (int)OrderType;
        fOrder.ID.Value = GetOrderNumber();
        fOrder.AMOUNT.Value = payInfo.Amount;
        fOrder.TAX.Value = payInfo.Tax;
        fOrder.TOTAL_AMOUNT.Value = payInfo.Total;
        fOrder.DATE.Value = DateTime.Now;
        if (OrderType == Ref_Order_Type.Delievery)
        {
          fOrder.DELIVERY_ID.Value = DeliveryNumber;
          fOrder.DELIVERY_TYPE.Value = (int)DeliveryType.Value;
        }
        else
        {
          fOrder.DELIVERY_ID.Value = string.Empty;
        }
        fOrder.STATUS.Value = (int)Ref_Order_Status.Placed;

        DalEntity result = rHarness.Insert(fOrder);
        InsertOrderItems();
        PrintOrder(this);
      }
    }

    private void PrintOrder(OD_List anOrderedItemFrame)
    {
      if (fOrder.STATUS.Value == (int)Ref_Order_Status.FinishPayment || fOrder.STATUS.Value == (int)Ref_Order_Status.NotPaid || fOrder.STATUS.Value == (int)Ref_Order_Status.Void)
        return;

      List<PrintInfo> ordersPrinted = new List<PrintInfo>();
      foreach (OrderedItem oi in anOrderedItemFrame.OrderedItems.Values)
      {
        ordersPrinted.Add(new PrintInfo() { Count = oi.Count, Menu = oi.GetMenuOrdered(), SubMenu = oi.GetOrderedSubMenus() });
      }
      ordersPrinted.Sort((T1, T2) => T1.Menu.ID_CAT.Value.CompareTo(T2.Menu.ID_CAT.Value));

      List<DalEntity> printers = rHarness.ReadEntities(new DAL_EN_Ref_Printer());
      Process_Printing pr = new Process_Printing(rHarness);
      pr.PrintForCook(ordersPrinted, printers, fOrder);
      if (fOrder.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
      {
        pr.PrintForManagement(ordersPrinted, printers, fOrder);
      }
      else
      {
        pr.PrintForCustomer(ordersPrinted, printers, fOrder);
      }
    }

    private void PlaceOrder(object sender, RoutedEventArgs e)
    {
      if (OrderType == Ref_Order_Type.Delievery)
      {
        if (!DeliveryType.HasValue)
        {
          orderTypeBorder.Background = new SolidColorBrush(Colors.Red);
          return;
        }
        else if (string.IsNullOrEmpty(DeliveryNumber))
        {
          RegisterID.Background = new SolidColorBrush(Colors.Red);
          return;
        }
        else
        {
          orderTypeBorder.Background = new SolidColorBrush(Colors.LightGray);
          RegisterID.Background = DefaultBackGround;
        }
      }

      CreateOrderDetails();

      PaymentPanel paymentPnl = new PaymentPanel(rHarness, this);
      paymentPnl.Order = fOrder;
      paymentPnl.Render();
    }


    public void UpdateNotificationStatus()
    {
      if (fOrder != null)
      {
        NotificationService.Content = fOrder.IsMessageSentOut.Value ? "Message already Sent out" : "Send Message";
        NotificationService.IsEnabled = fOrder != null && fOrder.ID_USER.Value >= 0 && !fOrder.IsMessageSentOut.Value;
        NotificationService.Background = fOrder.IsMessageSentOut.Value ? new SolidColorBrush(Colors.DarkGray) : new SolidColorBrush(Colors.LightBlue);
      }
      else
      {
        NotificationService.Content = "Send Message";
        NotificationService.IsEnabled = false;
      }
    }

    public void LoadingOrderedItems(DAL_EN_OrderDetails anOrderDetails)
    {
      if (anOrderDetails == null || anOrderDetails.Key == DalConst.KEY_UNDEFINED)
        return;

      fOrder = anOrderDetails.Clone() as DAL_EN_OrderDetails;
      UpdateNotificationStatus();
      if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
      {
        if (deliveryCmb == null)
        {
          GenDeliveryCombo();
        }
        deliveryCmb.SelectedItem = ((Ref_Deliverty_Type)anOrderDetails.DELIVERY_TYPE.Value).ToString();
        DeliveryNumber = anOrderDetails.DELIVERY_ID.Value;
      }

      List<DalEntity> orderItems = rHarness.ReadEntities(new DAL_EN_Order_Item() { ParentKey = anOrderDetails.Key });
      foreach (DalEntity enItem in orderItems)
      {
        DAL_EN_Order_Item item = enItem as DAL_EN_Order_Item;
        DAL_EN_Menu menu = new DAL_EN_Menu();
        menu.Key = item.ID_MENU.Value;
        rHarness.Read(menu);

        if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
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

          rHarness.Read(delPrice, filters);
          if (delPrice.PKEY.Value > 0 && delPrice.PRICE.Value > 0)
          {
            menu.PRICE.Value = delPrice.PRICE.Value;
          }
        }

        OrderedItem oItem;
        string itemKey = OrderedItem.GetOrderedItemId(menu, null);
        if (OrderedItems.ContainsKey(itemKey))
        {
          oItem = OrderedItems[itemKey];
          oItem.Count++;
          oItem.Update();
        }
        else
        {
          oItem = new OrderedItem(this, menu, rHarness);
          oItem.Count = item.QUANTITY.Value;
          OrderedItems[itemKey] = oItem;
          oItem.Render();
          DockPanel.SetDock(oItem.OrderItemFrame, Dock.Top);
          fOrderedListPanel.Children.Add(oItem.OrderItemFrame);
        }

        List<DalEntity> subItems = rHarness.ReadEntities(new DAL_EN_Sub_Order_Item() { ParentKey = item.Key });
        List<CHK_SubMenuItem> selected = new List<CHK_SubMenuItem>();
        foreach (DalEntity enSubItem in subItems)
        {
          DAL_EN_Sub_Order_Item subItem = enSubItem as DAL_EN_Sub_Order_Item;
          DAL_EN_Sub_Menu subMenu = new DAL_EN_Sub_Menu();
          subMenu.Key = subItem.ID_SUB_MENU.Value;
          rHarness.Read(subMenu);
          if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
          {
            //update sub item price for delivery
          }
          selected.Add(new CHK_SubMenuItem(subMenu));
        }
        oItem.UpdateSubMenus(selected);
        CalcTotal();
      }
    }

    public void ClearEntireOrderedItems()
    {
      fOrderedListPanel.Children.Clear();
      OrderedItems.Clear();
      fOrder = null;
      DeliveryNumber = string.Empty;
      UpdateNotificationStatus();
      CalcTotal();
    }
  }
}
