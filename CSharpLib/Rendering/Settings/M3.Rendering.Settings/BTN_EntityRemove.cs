using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Windows;

namespace M3.Rendering.Tools
{
  public class BTN_EntityRemove : BTN_Entity
  {
    public BTN_EntityRemove(DalEntity anEntity, DalHarness aHarness, RoutedEventHandler aRemoveHandler) : base(anEntity, aHarness, aRemoveHandler, "Remove")
    {
    }

    protected override void Entity_Click(object sender, RoutedEventArgs e)
    {
      rHarness.Delete(Entity);
      base.Entity_Click(sender, e);
    }
  }
}
