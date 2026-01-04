using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Tools
{
  public class BTN_Entity : Button
  {
    public DalEntity Entity;
    protected RoutedEventHandler rExternalClickHandler;

    public BTN_Entity(DalEntity anEntity, RoutedEventHandler anExternalClickHandler, string aText)
    {
      Entity = anEntity;
      Click += Entity_Click;
      Content = aText;
      rExternalClickHandler = anExternalClickHandler;
    }

    protected virtual void Entity_Click(object sender, RoutedEventArgs e)
    {
      rExternalClickHandler?.Invoke(sender, e);
      return;
    }
  }
}
