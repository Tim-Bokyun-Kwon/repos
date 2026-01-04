using M3.Dal.Entity;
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
  public class CHK_SubMenuItem : CheckBox
  {
    public DAL_EN_Sub_Menu SubMenu;

    public CHK_SubMenuItem(DAL_EN_Sub_Menu aSubMenu)
    {
      SubMenu = aSubMenu;
      Grid pnlSubMenu = new Grid();

      ColumnDefinition CancelCol = new ColumnDefinition();
      CancelCol.Width = new GridLength(2, GridUnitType.Star);

      ColumnDefinition okCol = new ColumnDefinition();
      okCol.Width = new GridLength(1, GridUnitType.Star);

      pnlSubMenu.ColumnDefinitions.Add(CancelCol);
      pnlSubMenu.ColumnDefinitions.Add(okCol);
      RowDefinition gridRow1 = new RowDefinition();
      gridRow1.Height = new GridLength(45);
      pnlSubMenu.RowDefinitions.Add(gridRow1);

      TextBlock name = new TextBlock();
      name.Text = " - " + aSubMenu.NAME.Value;
      Grid.SetRow(name, 0);
      Grid.SetColumn(name, 1);
      pnlSubMenu.Children.Add(name);

      TextBlock price = new TextBlock();
      price.Text = "$" + aSubMenu.PRICE.Value.ToString();
      price.TextAlignment = TextAlignment.Right;
      Grid.SetRow(price, 0);
      Grid.SetColumn(price, 0);
      pnlSubMenu.Children.Add(price);


      Content = pnlSubMenu;
      FontSize = 20;
      Margin = new System.Windows.Thickness(5, 0, 0, 5);
    }

  }
}
