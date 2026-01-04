using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.SplitBill
{
  public class CHK_OrderedItem : CheckBox
  {
    public string ID { get => OrderedItem.GetOrderedItemId(rItem.Menu, rItem.SelectedSubMenu, rItem.MenuComment); }
    private OrderedItem rItem { get; set; }

    public CHK_OrderedItem(OrderedItem anItem)
    {
      rItem = anItem;
      Height = 80;
      //Foreground = new SolidColorBrush(Colors.White);
      Render();
    }

    public OrderedItem GetItem()
    {
      return rItem;
    }

    public void Render()
    {
      rItem.Update();

      List<GridInfo> info = new List<GridInfo>();
      //info.Add(new GridInfo() { Component = rItem, Width = 0.1 });
      //info.AddRange(orItem.Render());
      info.Add(new GridInfo()
      {
        Component = new TextBox()
        {
          Text = rItem.GetPriceByCalc(),
          FontSize = 15,
          IsEnabled = false,
          BorderBrush = null,
          VerticalAlignment = VerticalAlignment.Center
        },
        Width = 0.3
      });
      info.Add(new GridInfo() { Component = new TextBox() { Text = rItem.MenuName.Text, FontSize = 15, BorderBrush = null, IsEnabled = false } });
      Border rowBorder = Gen_Border.RenderBorder();
      Grid row = Gen_Grid.RenderGrid(info);
      row.Background = new SolidColorBrush(Colors.White);
      RowDefinition rowdef = new RowDefinition();
      rowdef.Height = new GridLength(50, GridUnitType.Pixel);

      row.RowDefinitions.Add(rowdef);
      rowBorder.Child = row;
      rowBorder.Width = 600;
      //rowBorder.Height = 80;
      rowBorder.Margin = new Thickness(0, 0, 0, 10);
      Content = rowBorder;
    }
  }
}
