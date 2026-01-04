using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Collections.Generic;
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

    public BTN_MenuCategory(DAL_EN_MenuCategory aCategory, StackPanel aMenuItemPanel, MenuItemBuilder aMenuItemBuilder, OD_List anOrderedPanel, StackPanel aCatPanel)
    {
      rCategory = aCategory;
      this.Click += UpdateMenuItems;
      MenuItemPnl = aMenuItemPanel;
      Height = 70;
      Content = aCategory.CAT_DESC.Value;
      rMIBuilder = aMenuItemBuilder;
      rOrderedPnl = anOrderedPanel;
      rCatPnl = aCatPanel;
      FontSize = 15;
      Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
      Margin = new Thickness(5);
    }



    private const int NumberOfButtonsInRow = 2;
    public void UpdateMenuItems(object sender, RoutedEventArgs e)
    {
      foreach (FrameworkElement cat in rCatPnl.Children)
      {
        BTN_MenuCategory catItem = cat as BTN_MenuCategory;
        catItem.ClearValue(Button.BackgroundProperty);
      }

      this.Background = new SolidColorBrush(Colors.LightBlue);
      MenuItemPnl.Children.Clear();
      List<DAL_EN_Menu> menus = rMIBuilder.GenMenuItem(rCategory.PKEY.Value, rOrderedPnl.OrderType, rOrderedPnl?.SelectedDelivery?.ID);

      List<BTN_MenuItem> itembuffer = new List<BTN_MenuItem>();
      for (int idx = 0; idx < menus.Count; idx++)
      {
        BTN_MenuItem mn = new BTN_MenuItem(menus[idx], rOrderedPnl);
        if (idx != 0 && (idx + 1) % NumberOfButtonsInRow == 0)
        {
          List<GridInfo> gridInfo = new List<GridInfo>();
          foreach (BTN_MenuItem item in itembuffer)
          {
            gridInfo.Add(new GridInfo() { Component = item });
          }
          gridInfo.Add(new GridInfo() { Component = mn });
          MenuItemPnl.Children.Add(Gen_Grid.RenderGrid(gridInfo));
          itembuffer.Clear();
        }
        else
        {
          itembuffer.Add(mn);
        }
      }

      if (itembuffer.Count > 0)
      {
        List<GridInfo> gridInfo = new List<GridInfo>();
        foreach (BTN_MenuItem mn in itembuffer)
        {
          gridInfo.Add(new GridInfo() { Component = mn });
        }

        for (int idx = 0; idx < NumberOfButtonsInRow - itembuffer.Count; idx++)
        {
          gridInfo.Add(new GridInfo() { Component = new TextBlock() { IsEnabled = false } });
        }
        MenuItemPnl.Children.Add(Gen_Grid.RenderGrid(gridInfo));
      }
    }
  }
}
