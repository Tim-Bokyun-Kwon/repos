using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;

namespace M3.Rendering.Tools
{
  public class MessageboxManager
  {
    public void ShowMessagebox(string message, string caption, MessageBoxImage icon)
    {
      MessageBox.Show(message, caption, MessageBoxButton.OK, icon);
    }
  }
}
