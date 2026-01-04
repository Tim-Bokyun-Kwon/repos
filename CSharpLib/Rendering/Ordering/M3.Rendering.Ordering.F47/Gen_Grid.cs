using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class GridInfo
  {
    public UIElement Component { get; set; }
    public int Width = 1;
    public int RowIdx = 0;
  }

  public class Gen_Grid
  {

    public static Grid RenderGrid(List<GridInfo> aGridInfos)
    {
      Grid result = new Grid();
      for (int idx = 0; idx < aGridInfos.Count; idx++)
      {
        GridInfo info = aGridInfos[idx];
        ColumnDefinition otcol = new ColumnDefinition();
        otcol.Width = new GridLength(info.Width, GridUnitType.Star);
        result.ColumnDefinitions.Add(otcol);

        Grid.SetRow(info.Component, info.RowIdx);
        Grid.SetColumn(info.Component, idx);
        result.Children.Add(info.Component);
      }

      return result;
    }
  }
}
