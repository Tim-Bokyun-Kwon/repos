using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
  public class BTN_MenuCategory : Button
  {
    private DAL_EN_MenuCategory rCategory { get; set; }
    private StackPanel MenuItemPnl { get; set; }
    private MenuItemBuilder rMIBuilder;
    private OD_List rOrderedPnl;
    private StackPanel rCatPnl;
    public DalHarness Harness;

    public BTN_MenuCategory(DAL_EN_MenuCategory aCategory, StackPanel aMenuItemPanel, MenuItemBuilder aMenuItemBuilder, OD_List anOrderedPanel, StackPanel aCatPanel)
    {
      rCategory = aCategory;
      this.Click += UpdateMenuItems;
      MenuItemPnl = aMenuItemPanel;
      Height = 50;
      Content = aCategory.CAT_DESC.Value;
      rMIBuilder = aMenuItemBuilder;
      rOrderedPnl = anOrderedPanel;
      rCatPnl = aCatPanel;
    }

    public void UpdateMenuItems(object sender, RoutedEventArgs e)
    {
      foreach (FrameworkElement cat in rCatPnl.Children)
      {
        BTN_MenuCategory catItem = cat as BTN_MenuCategory;
        catItem.ClearValue(Button.BackgroundProperty);
      }

      this.Background = new SolidColorBrush(Colors.LightBlue);
      MenuItemPnl.Children.Clear();
      List<DAL_EN_Menu> menus = rMIBuilder.GenMenuItem(rCategory.PKEY.Value, rOrderedPnl.OrderType, rOrderedPnl.DeliveryType);
      foreach (DAL_EN_Menu mn in menus)
      {
        MenuItemPnl.Children.Add(new BTN_MenuItem(mn, rOrderedPnl, Harness));
      }
    }
  }
}
