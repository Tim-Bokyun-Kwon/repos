using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Tools
{
  public class BTN_Entity : Button
  {
    public DalEntity Entity;
    protected DalHarness rHarness;
    protected RoutedEventHandler rExternalClickHandler;

    public BTN_Entity(DalEntity anEntity, DalHarness aHarness, RoutedEventHandler anExternalClickHandler, string aText)
    {
      Entity = anEntity;
      rHarness = aHarness;
      Click += Entity_Click;
      Content = aText;
      rExternalClickHandler = anExternalClickHandler;
    }

    protected virtual void Entity_Click(object sender, RoutedEventArgs e)
    {
      rExternalClickHandler(sender, e);
      return;
    }
  }
}
