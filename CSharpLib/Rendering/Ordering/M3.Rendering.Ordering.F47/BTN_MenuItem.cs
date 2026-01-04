using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class BTN_MenuItem : Button
  {
    private DAL_EN_Menu rMenu;
    private OD_List rOrderedItemFrame;
    private DalHarness rHarness;

    public BTN_MenuItem(DAL_EN_Menu aMenuItem, OD_List anOrderedItemFrame, DalHarness aHarness)
    {
      rMenu = aMenuItem;
      Height = 50;
      Content = aMenuItem.NAME.Value + "\t\tCAD $" + aMenuItem.PRICE.Value;
      rOrderedItemFrame = anOrderedItemFrame;
      this.Click += AddOrderList;
      rHarness = aHarness;
    }

    public void AddOrderList(DAL_EN_Menu aMenu)
    {
      OrderedItem oItem;
      string itemKey = OrderedItem.GetOrderedItemId(aMenu, null);
      if (rOrderedItemFrame.OrderedItems.ContainsKey(itemKey))
      {
        oItem = rOrderedItemFrame.OrderedItems[itemKey];
        oItem.Count++;
        oItem.Update();
      }
      else
      {
        oItem = new OrderedItem(rOrderedItemFrame, rMenu, rHarness);
        rOrderedItemFrame.OrderedItems[itemKey] = oItem;
        oItem.Render();
        DockPanel.SetDock(oItem.OrderItemFrame, Dock.Top);
        rOrderedItemFrame.fOrderedListPanel.Children.Add(oItem.OrderItemFrame);
      }
      rOrderedItemFrame.CalcTotal();
    }

    public void AddOrderList(object sender, RoutedEventArgs e)
    {
      AddOrderList(rMenu);
    }
  }
}
