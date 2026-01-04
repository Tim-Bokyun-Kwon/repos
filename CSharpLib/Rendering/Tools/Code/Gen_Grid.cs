using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
  public class GridInfo
  {
    public UIElement Component { get; set; }
    public double Width = 1;
    public double Height = 0;
    public int RowIdx = 0;
  }

  public class Gen_Grid
  {

    public static Grid RenderGrid(List<GridInfo> aGridInfos, int aRowIndex)
    {
      Grid grid = RenderGrid(aGridInfos);
      int value = aRowIndex % 2;
      if (value > 0)
      {
        grid.Background = new SolidColorBrush(Colors.WhiteSmoke);
      }

      return grid;
    }

    public static Grid RenderGrid(List<GridInfo> aGridInfos)
    {
      Grid result = new Grid();
      double maxHeight = 0;
      for (int idx = 0; idx < aGridInfos.Count; idx++)
      {
        GridInfo info = aGridInfos[idx];
        if (info.Height > maxHeight)
        {
          maxHeight = info.Height;
        }
        ColumnDefinition otcol = new ColumnDefinition();
        otcol.Width = new GridLength(info.Width, GridUnitType.Star);
        result.ColumnDefinitions.Add(otcol);

        Grid.SetRow(info.Component, info.RowIdx);
        Grid.SetColumn(info.Component, idx);
        result.Children.Add(info.Component);
      }

      if (maxHeight > 0)
      {
        RowDefinition rowDef = new RowDefinition() { Height = new GridLength(maxHeight, GridUnitType.Pixel) };
        result.RowDefinitions.Add(rowDef);
      }

      return result;
    }

    public static void AddGridItems(Grid aGrid, List<GridInfo> aGridInfos)
    {
      for (int idx = 0; idx < aGridInfos.Count; idx++)
      {
        GridInfo info = aGridInfos[idx];
        ColumnDefinition otcol = new ColumnDefinition();
        otcol.Width = new GridLength(info.Width, GridUnitType.Star);
        aGrid.ColumnDefinitions.Add(otcol);

        Grid.SetRow(info.Component, info.RowIdx);
        Grid.SetColumn(info.Component, idx + aGrid.Children.Count - 1);
        aGrid.Children.Add(info.Component);
      }
    }

    public static Grid GenEmptyRow(int aHeight)
    {
      List<GridInfo> emptyRowInfo = new List<GridInfo>();
      emptyRowInfo.Add(new GridInfo() { Component = new TextBlock() { Height = aHeight } });
      return RenderGrid(emptyRowInfo);
    }
  }
}
