using M3.Dal.Entity;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
  public class CHK_SubMenuItem : CheckBox
  {
    public DAL_EN_Sub_Menu SubMenu;

    public CHK_SubMenuItem(DAL_EN_Sub_Menu aSubMenu)
    {
      SubMenu = aSubMenu;

      TextBlock price = new TextBlock();
      price.Text = "$" + aSubMenu.PRICE.Value.ToString();
      price.TextAlignment = TextAlignment.Right;
      GridInfo priceInfo = new GridInfo() { Component = price };

      TextBlock name = new TextBlock();
      name.Text = " - " + aSubMenu.NAME.Value;
      GridInfo descInfo = new GridInfo() { Component = name, Width = 2 };
      Grid pnlSubMenu = Gen_Grid.RenderGrid(new List<GridInfo>() { priceInfo, descInfo });

      Content = pnlSubMenu;
      LayoutTransform = new ScaleTransform(1.8, 1.8);
      //FontSize = 20;
      Margin = new System.Windows.Thickness(5, 0, 0, 5);
    }

  }
}
