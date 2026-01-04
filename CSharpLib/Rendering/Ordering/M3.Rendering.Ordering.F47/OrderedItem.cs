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
  public class OrderedItem
  {
    public string OrderItemId
    {
      get { return Id; }
    }

    private string Id = string.Empty;
    public int Count = 1;
    public Grid OrderItemFrame { get; set; }
    private DAL_EN_Menu rMenu;
    private List<DAL_EN_Sub_Menu> fSelectedSubMenu;
    private TextBox NumCount;
    private TextBox Pricebox;
    public TextBox MenuName;
    private OD_List rOrderedListFrame;
    private Button fRemoveAll;
    private Grid fMenuInfo;
    private Grid functions;
    public double Price { get; set; }
    private List<DAL_EN_Sub_Menu> fAvailableSubMenus;
    private DalHarness rHarness;
    //public Border ItemBorder;

    public OrderedItem(OD_List anOrderListFrame, DAL_EN_Menu aMenu, DalHarness aHarness)
    {
      fSelectedSubMenu = new List<DAL_EN_Sub_Menu>();
      Id = GetOrderedItemId(aMenu, fSelectedSubMenu);
      rMenu = aMenu;
      rOrderedListFrame = anOrderListFrame;
      fAvailableSubMenus = new List<DAL_EN_Sub_Menu>();
      rHarness = aHarness;
    }

    public DAL_EN_Menu Menu { get { return rMenu; } }
    public List<DAL_EN_Sub_Menu> SelectedSubMenu { get { return fSelectedSubMenu; } }

    public DAL_EN_Menu GetMenuOrdered()
    {
      return rMenu;
    }

    public List<DAL_EN_Sub_Menu> GetOrderedSubMenus()
    {
      return fSelectedSubMenu;
    }

    public static string GetOrderedItemId(DAL_EN_Menu aMenu, List<DAL_EN_Sub_Menu> aSubMenus)
    {
      string id = aMenu.PKEY.Value + "_" + (aSubMenus == null || aSubMenus.Count == 0 ? DalConst.KEY_UNDEFINED.ToString() : string.Join("_", aSubMenus.ConvertAll<int>(x => x.PKEY.Value)));
      return id;
    }

    public void Render()
    {
      if (rMenu != null && rMenu.PKEY.Value != DalConst.KEY_UNDEFINED)
      {
        List<DalEntity> subMenus = rHarness.ReadEntities(new DAL_EN_Sub_Menu() { ParentKey = rMenu.PKEY.Value }, null);
        foreach (DalEntity sub in subMenus)
        {
          DAL_EN_Sub_Menu subMenu = sub as DAL_EN_Sub_Menu;
          fAvailableSubMenus.Add(subMenu);
        }
      }

      OrderItemFrame = new Grid();

      ColumnDefinition menuInfoCol = new ColumnDefinition();
      menuInfoCol.Width = new GridLength(2, GridUnitType.Star);

      ColumnDefinition funcCol = new ColumnDefinition();
      funcCol.Width = new GridLength(2, GridUnitType.Star);

      OrderItemFrame.ColumnDefinitions.Add(menuInfoCol);
      OrderItemFrame.ColumnDefinitions.Add(funcCol);

      GenMenuInfo();

      Grid.SetRow(fMenuInfo, 0);
      Grid.SetColumn(fMenuInfo, 0);
      OrderItemFrame.Children.Add(fMenuInfo);

      functions = GenFunctions();
      //ListBox bx = new ListBox();
      //bx.Items.Add(functions);


      Grid.SetRow(functions, 0);
      Grid.SetColumn(functions, 1);
      OrderItemFrame.Children.Add(functions);
    }

    private void GenMenuInfo()
    {
      fMenuInfo = new Grid();
      //ItemBorder.Child = OrderItemFrame;

      ColumnDefinition CountCol = new ColumnDefinition();
      CountCol.Width = new GridLength(1, GridUnitType.Star);

      ColumnDefinition MenuNameCol = new ColumnDefinition();
      MenuNameCol.Width = new GridLength(4, GridUnitType.Star);

      ColumnDefinition priceCol = new ColumnDefinition();
      priceCol.Width = new GridLength(2, GridUnitType.Star);

      ColumnDefinition funcClm = new ColumnDefinition();
      priceCol.Width = new GridLength(2, GridUnitType.Star);

      fMenuInfo.ColumnDefinitions.Add(CountCol);
      fMenuInfo.ColumnDefinitions.Add(MenuNameCol);
      fMenuInfo.ColumnDefinitions.Add(priceCol);

      RowDefinition gridRow1 = new RowDefinition();
      gridRow1.Height = new GridLength(45);

      fMenuInfo.RowDefinitions.Add(gridRow1);

      //order count
      NumCount = new TextBox();
      NumCount.Text = Count.ToString();
      Grid.SetRow(NumCount, 0);
      Grid.SetColumn(NumCount, 0);
      fMenuInfo.Children.Add(NumCount);

      //order name
      ScrollViewer scView = new ScrollViewer();
      MenuName = new TextBox();
      MenuName.Text = rMenu.NAME.Value;
      if (fSelectedSubMenu.Count > 0)
      {
        MenuName.Text += string.Join("\n", fSelectedSubMenu.ConvertAll<string>(x => x.NAME.Value));
      }
      scView.Content = MenuName;

      Grid.SetRow(scView, 0);
      Grid.SetColumn(scView, 1);
      fMenuInfo.Children.Add(scView);

      //price
      Pricebox = new TextBox();
      Pricebox.Text = CalculatePrice(rMenu, fSelectedSubMenu);
      Grid.SetRow(Pricebox, 0);
      Grid.SetColumn(Pricebox, 2);
      fMenuInfo.Children.Add(Pricebox);
    }


    private Grid GenFunctions()
    {
      functions = new Grid();
      RowDefinition gridRow1 = new RowDefinition();
      gridRow1.Height = new GridLength(45);

      functions.RowDefinitions.Add(gridRow1);

      ColumnDefinition removeClm = new ColumnDefinition();
      removeClm.Width = new GridLength(2, GridUnitType.Star);
      functions.ColumnDefinitions.Add(removeClm);
      Button remove = new Button();
      remove.Content = "Remove";
      remove.Click += RemoveOrderedItem;

      Grid.SetRow(remove, 0);
      Grid.SetColumn(remove, 0);
      functions.Children.Add(remove);

      ColumnDefinition addOnClm = new ColumnDefinition();
      addOnClm.Width = new GridLength(2, GridUnitType.Star);
      functions.ColumnDefinitions.Add(addOnClm);

      Button addOn = new Button();
      addOn.Content = "Add On";
      addOn.Click += ShowSubMenu;


      Grid.SetRow(addOn, 0);
      Grid.SetColumn(addOn, 1);
      functions.Children.Add(addOn);
      AddRemoveAll();

      return functions;
    }

    private void ShowSubMenu(object sender, RoutedEventArgs e)
    {
      Popup subMenuwin = new Popup();
      subMenuwin.Width = 600;
      subMenuwin.Height = 600;
      subMenuwin.VerticalOffset = rOrderedListFrame.Main.Top + rOrderedListFrame.Main.Height / 2 - subMenuwin.Height / 2;
      subMenuwin.HorizontalOffset = rOrderedListFrame.Main.Left + rOrderedListFrame.Main.Width / 2 - subMenuwin.Width / 2;
      subMenuwin.Placement = PlacementMode.RelativePoint;
      rOrderedListFrame.Main.IsEnabled = false;
      SubMenuPanel subPnl = new SubMenuPanel(fAvailableSubMenus, fSelectedSubMenu, subMenuwin, this);
      subPnl.Render();
    }

    public void ActivateMain()
    {
      rOrderedListFrame.Main.IsEnabled = true;
    }

    public void UpdateSubMenus(List<CHK_SubMenuItem> aSelectedSubMenus)
    {
      fSelectedSubMenu.Clear();

      foreach (CHK_SubMenuItem subMenu in aSelectedSubMenus)
      {
        fSelectedSubMenu.Add(subMenu.SubMenu);
      }

      fSelectedSubMenu.Sort((T1, T2) => T1.PKEY.Value.CompareTo(T2.PKEY.Value));
      string newId = GetOrderedItemId(rMenu, fSelectedSubMenu);
      rOrderedListFrame.OrderedItems.Remove(Id);
      if (rOrderedListFrame.OrderedItems.ContainsKey(newId))
      {
        OrderedItem oItem = rOrderedListFrame.OrderedItems[newId];
        oItem.Count += Count;
        oItem.Update();

        //remove itself
        RemoveAllOrderedItem(null, null);
      }
      else
      {
        Id = newId;
        rOrderedListFrame.OrderedItems[Id] = this;
      }

      Update();
    }

    private void AddRemoveAll()
    {

      if (Count > 1 && fRemoveAll == null)
      {
        fRemoveAll = new Button();
        fRemoveAll.Content = "Remove All";
        fRemoveAll.Click += RemoveAllOrderedItem;

        ColumnDefinition removeAllClm = new ColumnDefinition();
        removeAllClm.Width = new GridLength(2, GridUnitType.Star);
        functions.ColumnDefinitions.Add(removeAllClm);

        Grid.SetRow(fRemoveAll, 0);
        Grid.SetColumn(fRemoveAll, 2);
        functions.Children.Add(fRemoveAll);
      }
    }

    private void UpdateMenuName()
    {
      MenuName.Text = rMenu.NAME.Value;
      if (fSelectedSubMenu.Count > 0)
      {
        MenuName.Text += "\n" + string.Join("\n", fSelectedSubMenu.ConvertAll<string>(x => x.NAME.Value));
      }
    }

    public void Update()
    {
      NumCount.Text = Count.ToString();
      Pricebox.Text = CalculatePrice(rMenu, fSelectedSubMenu);
      UpdateMenuName();
      AddRemoveAll();
      rOrderedListFrame.CalcTotal();
    }

    public string GetPriceByCalc()
    {
      return CalculatePrice(rMenu, fSelectedSubMenu);
    }


    private string CalculatePrice(DAL_EN_Menu aMenu, List<DAL_EN_Sub_Menu> aSubMenus)
    {
      double localPrice = 0;
      foreach (DAL_EN_Sub_Menu subMenu in aSubMenus)
      {
        localPrice += subMenu.PRICE.Value;
      }
      Price = Math.Round(Count * (aMenu.PRICE.Value + localPrice), 2, MidpointRounding.ToEven);
      return "$ " + Price.ToString("0.##");
    }

    private void RemoveOrderedItem(object sender, RoutedEventArgs e)
    {
      Count--;
      if (Count > 0)
      {
        NumCount.Text = Count.ToString();
        Pricebox.Text = CalculatePrice(rMenu, fSelectedSubMenu);
        rOrderedListFrame.CalcTotal();
      }
      else
      {
        RemoveAllOrderedItem(null, null);
      }
    }

    private void RemoveAllOrderedItem(object sender, RoutedEventArgs e)
    {
      rOrderedListFrame.fOrderedListPanel.Children.Remove(OrderItemFrame);
      rOrderedListFrame.OrderedItems.Remove(Id);
      rOrderedListFrame.CalcTotal();
    }
  }
}
