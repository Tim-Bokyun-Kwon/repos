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
  public class Gen_Border
  {
    public static Border RenderBorder()
    {
      Border result = new Border();
      result.Background = new SolidColorBrush(Colors.LightGray);
      result.BorderThickness = new Thickness(1);
      result.BorderBrush = new SolidColorBrush(Colors.SlateGray);
      result.CornerRadius = new CornerRadius(5);
      result.Padding = new Thickness(5);

      return result;
    }
  }
}
